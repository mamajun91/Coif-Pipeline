using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace coif.FluentPipeline.Advanced
{
    using coif.FluentPipeline.Core;

    public static class PipeAsyncCircuitBreakerExtensions
    {
        private static readonly ConcurrentDictionary<string, CircuitState> _circuits = new();

        public static async Task<PipeAsync<T>> WithCircuitBreaker<T>(
            this Func<Task<PipeAsync<T>>> pipeFactory,
            string key,
            int failureThreshold,
            TimeSpan openDuration)
        {
            var state = _circuits.GetOrAdd(key, _ => new CircuitState());

            if (state.IsOpen && DateTime.UtcNow < state.OpenUntil)
            {
                Console.WriteLine($" Circuit '{key}' ouvert, exécution bloquée jusqu’à {state.OpenUntil:T}");
                return new PipeAsync<T>(default!, new InvalidOperationException($"Circuit '{key}' actuellement ouvert"));
            }

            try
            {
                var result = await pipeFactory().ConfigureAwait(false);
                if (result.IsOk)
                {
                    state.Reset();
                    return result;
                }

                state.RegisterFailure(failureThreshold, openDuration);
                return result;
            }
            catch (Exception ex)
            {
                state.RegisterFailure(failureThreshold, openDuration);
                return new PipeAsync<T>(default!, ex);
            }
        }

        private sealed class CircuitState
        {
            private int _failures = 0;
            public bool IsOpen => OpenUntil > DateTime.UtcNow;
            public DateTime OpenUntil { get; private set; }

            public void RegisterFailure(int threshold, TimeSpan duration)
            {
                _failures++;
                if (_failures >= threshold)
                {
                    OpenUntil = DateTime.UtcNow.Add(duration);
                    Console.WriteLine($" Circuit ouvert ({threshold} échecs, verrouillé {duration.TotalSeconds}s).");
                }
            }

            public void Reset()
            {
                _failures = 0;
                OpenUntil = DateTime.MinValue;
            }
        }
    }
}
