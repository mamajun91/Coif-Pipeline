using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using coif.FluentPipeline.Core;
using coif.FluentPipeline.Domain;

namespace coif.FluentPipeline.Experimental
{
    public sealed class PipelineSmartBuilder<T>
    {
        private readonly Func<Task<PipeAsync<T>>> _flow;
        private readonly IReadOnlyList<(Func<T, bool> Predicate, string Message)> _validations;
        private readonly Func<Task>? _saveAction;
        private readonly Action<T>? _logAction;

        private PipelineSmartBuilder(
            Func<Task<PipeAsync<T>>> flow,
            IEnumerable<(Func<T, bool> Predicate, string Message)>? validations = null,
            Func<Task>? save = null,
            Action<T>? log = null)
        {
            _flow = flow;
            _validations = validations?.ToArray() ?? Array.Empty<(Func<T, bool>, string)>();
            _saveAction = save;
            _logAction = log;
        }

        public static PipelineSmartBuilder<T> Start(Func<Task<PipeAsync<T>>> start)
            => new(start);

        public PipelineSmartBuilder<T> Validate(Func<T, bool> predicate, string message)
            => new(_flow, _validations.Append((predicate, message)), _saveAction, _logAction);

        public PipelineSmartBuilder<R> Step<R>(Func<T, Task<R>> transform)
            => new(async () =>
            {
                var pipe = await _flow().ConfigureAwait(false);
                var validated = await pipe.EnsureAsync(
                    t => Task.FromResult(_validations.All(v => v.Predicate(t))),
                    "Validation échouée").ConfigureAwait(false);
                return await validated.MapAsync(transform).ConfigureAwait(false);
            });

        public PipelineSmartBuilder<R> Step<R>(Func<T, R> transform)
            => Step(t => Task.FromResult(transform(t)));

        public PipelineSmartBuilder<T> Tap(Func<Task>? save = null, Action<T>? log = null)
            => new(_flow, _validations, save ?? _saveAction, log ?? _logAction);

        public PipelineSmartBuilder<T> Catch(Func<Exception, T> handler)
            => new(async () =>
            {
                try
                {
                    return await _flow().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SmartBuilder] Exception interceptée : {ex.GetType().Name} - {ex.Message}");
                    return PipeAsync.From(handler(ex));
                }
            }, _validations, _saveAction, _logAction);

        public async Task<T> RunAsync()
        {
            var pipe = await _flow().ConfigureAwait(false);

            if (_saveAction != null)
                await _saveAction().ConfigureAwait(false);

            if (_logAction != null)
                await pipe.TapAsync(_logAction).ConfigureAwait(false);

            return await pipe.UnwrapAsync().ConfigureAwait(false);
        }
    }
}
