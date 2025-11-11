using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace coif.FluentPipeline.Core
{
    /// <summary>
    /// PipeAsync<T> : pipeline fonctionnel et asynchrone.
    /// Permet de composer plusieurs étapes métier (map, bind, tap, ensure, etc.)
    /// tout en traçant chaque exécution (OK / FAIL) et en conservant le type exact
    /// de l’erreur capturée.
    /// </summary>
    public sealed class PipeAsync<T>
    {
        private readonly T? _value;
        private readonly Exception? _error;
        private readonly Guid _traceId;
        private readonly int _stepIndex;
        private readonly List<string> _trace;

        internal PipeAsync(T? value, Exception? error = null, Guid? traceId = null, int stepIndex = 0, List<string>? trace = null)
        {
            _value = value;
            _error = error;
            _traceId = traceId ?? Guid.NewGuid();
            _stepIndex = stepIndex;
            _trace = trace ?? new List<string> { $"[Init] {typeof(T).Name}" };
        }

        public static PipeAsync<T> From(T value)
        {
            var id = Guid.NewGuid();
            var trace = new List<string> { $"[{DateTime.UtcNow:O}] [Trace:{id}] [#0] Init OK - {typeof(T).Name}" };
            return new PipeAsync<T>(value, null, id, 0, trace);
        }

        public static async Task<PipeAsync<T>> From(Task<T> task)
        {
            var id = Guid.NewGuid();
            var trace = new List<string>();
            try
            {
                var result = await task.ConfigureAwait(false);
                trace.Add($"[{DateTime.UtcNow:O}] [Trace:{id}] [#0] Init OK - {typeof(T).Name}");
                return new PipeAsync<T>(result, null, id, 0, trace);
            }
            catch (Exception ex)
            {
                trace.Add($"[{DateTime.UtcNow:O}] [Trace:{id}] [#0] Init FAIL - {ex.GetType().Name}: {ex.Message}");
                return new PipeAsync<T>(default, ex, id, 0, trace);
            }
        }

        public bool IsOk => _error is null;
        public Exception? Error => _error;

        private void Log(int index, string step, string msg, bool? ok)
        {
            var status = ok is true ? "OK" : ok is false ? "FAIL" : "...";
            var line = $"[{DateTime.UtcNow:O}] [Trace:{_traceId}] [#{index}] [{step}] {status} - {msg}";
            _trace.Add(line);
            Console.WriteLine(line);
        }

        public async Task<T> UnwrapAsync()
        {
            if (_error is not null) throw _error;
            Log(_stepIndex + 1, "Unwrap", $"Returning {typeof(T).Name}", ok: true);
            return await Task.FromResult(_value!);
        }

        public async Task<PipeAsync<R>> MapAsync<R>(Func<T, Task<R>> f, string? name = null)
        {
            var stepName = name ?? $"MapAsync {typeof(T).Name}->{typeof(R).Name}";
            var nextIndex = _stepIndex + 1;

            if (_error is not null)
            {
                Log(nextIndex, stepName, $"Skipped (previous error: {_error.GetType().Name}: {_error.Message})", ok: false);
                return new PipeAsync<R>(default, _error, _traceId, nextIndex, _trace);
            }

            try
            {
                Log(nextIndex, stepName, "Executing", ok: null);
                var r = await f(_value!).ConfigureAwait(false);
                Log(nextIndex, stepName, "OK", ok: true);
                return new PipeAsync<R>(r, null, _traceId, nextIndex, _trace);
            }
            catch (Exception ex)
            {
                Log(nextIndex, stepName, $"{ex.GetType().Name}: {ex.Message}", ok: false);
                return new PipeAsync<R>(default, ex, _traceId, nextIndex, _trace);
            }
        }

        public Task<PipeAsync<R>> MapAsync<R>(Func<T, R> f, string? name = null)
            => MapAsync<R>(t => Task.FromResult(f(t)), name);

        public async Task<PipeAsync<R>> BindAsync<R>(Func<T, Task<PipeAsync<R>>> f, string? name = null)
        {
            var stepName = name ?? $"BindAsync {typeof(T).Name}->{typeof(R).Name}";
            var nextIndex = _stepIndex + 1;

            if (_error is not null)
            {
                Log(nextIndex, stepName, $"Skipped (previous error: {_error.GetType().Name}: {_error.Message})", ok: false);
                return new PipeAsync<R>(default, _error, _traceId, nextIndex, _trace);
            }

            try
            {
                Log(nextIndex, stepName, "Executing", ok: null);
                var result = await f(_value!).ConfigureAwait(false);
                Log(nextIndex, stepName, result._error is null ? "OK" : $"Inner FAIL: {result._error.GetType().Name}: {result._error.Message}", ok: result._error is null);
                result._trace.AddRange(_trace);
                return result;
            }
            catch (Exception ex)
            {
                Log(nextIndex, stepName, $"{ex.GetType().Name}: {ex.Message}", ok: false);
                return new PipeAsync<R>(default, ex, _traceId, nextIndex, _trace);
            }
        }

        public async Task<PipeAsync<T>> TapAsync(Func<T, Task> action, string? name = null)
        {
            var stepName = name ?? $"TapAsync {typeof(T).Name}";
            var nextIndex = _stepIndex + 1;

            if (_error is not null)
            {
                Log(nextIndex, stepName, $"Skipped (previous error: {_error.GetType().Name}: {_error.Message})", ok: false);
                return this;
            }

            try
            {
                Log(nextIndex, stepName, "Executing", ok: null);
                await action(_value!).ConfigureAwait(false);
                Log(nextIndex, stepName, "OK", ok: true);
                return new PipeAsync<T>(_value, null, _traceId, nextIndex, _trace);
            }
            catch (Exception ex)
            {
                Log(nextIndex, stepName, $"{ex.GetType().Name}: {ex.Message}", ok: false);
                return new PipeAsync<T>(default, ex, _traceId, nextIndex, _trace);
            }
        }

        public Task<PipeAsync<T>> TapAsync(Action<T> action, string? name = null)
            => TapAsync(t => { action(t); return Task.CompletedTask; }, name);

        public async Task<PipeAsync<T>> EnsureAsync(Func<T, Task<bool>> predicate, string errorMessage, string? name = null)
        {
            var stepName = name ?? $"EnsureAsync {typeof(T).Name}";
            var nextIndex = _stepIndex + 1;

            if (_error is not null)
            {
                Log(nextIndex, stepName, $"Skipped (previous error: {_error.GetType().Name}: {_error.Message})", ok: false);
                return this;
            }

            try
            {
                Log(nextIndex, stepName, "Checking", ok: null);
                var ok = await predicate(_value!).ConfigureAwait(false);
                if (!ok)
                {
                    var ex = new InvalidOperationException(errorMessage);
                    Log(nextIndex, stepName, $"{ex.GetType().Name}: {ex.Message}", ok: false);
                    return new PipeAsync<T>(default, ex, _traceId, nextIndex, _trace);
                }
                Log(nextIndex, stepName, "OK", ok: true);
                return new PipeAsync<T>(_value, null, _traceId, nextIndex, _trace);
            }
            catch (Exception ex)
            {
                Log(nextIndex, stepName, $"{ex.GetType().Name}: {ex.Message}", ok: false);
                return new PipeAsync<T>(default, ex, _traceId, nextIndex, _trace);
            }
        }

        public Task<PipeAsync<T>> EnsureAsync(Func<T, bool> predicate, string errorMessage, string? name = null)
            => EnsureAsync(t => Task.FromResult(predicate(t)), errorMessage, name);

        public PipeAsync<T> MapError(Func<Exception, Exception> mapError)
        {
            if (_error is null) return this;
            Log(_stepIndex + 1, "MapError", $"Mapping error ({_error.GetType().Name})", ok: false);
            return new PipeAsync<T>(default, mapError(_error), _traceId, _stepIndex + 1, _trace);
        }

        public PipeAsync<T> OnError(Action<Exception> handler)
        {
            if (_error is not null)
            {
                Log(_stepIndex + 1, "OnError", $"Handler invoked: {_error.GetType().Name}: {_error.Message}", ok: false);
                handler(_error);
            }
            return this;
        }

        public IReadOnlyList<string> GetTrace() => _trace.AsReadOnly();
    }

    public static class PipeAsync
    {
        public static PipeAsync<T> From<T>(T value) => PipeAsync<T>.From(value);
        public static Task<PipeAsync<T>> From<T>(Task<T> task) => PipeAsync<T>.From(task);
    }
}
