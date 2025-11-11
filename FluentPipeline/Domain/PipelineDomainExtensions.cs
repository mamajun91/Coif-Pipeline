using System;
using System.Threading.Tasks;
using coif.FluentPipeline.Core;


namespace coif.FluentPipeline.Domain
{
    using FluentPipeline;

    /// <summary>
    /// Extensions "métier" pour PipeAsync<T> : validation, step, mapping sur Task<PipeAsync<T>>.
    /// </summary>
    public static class PipelineDomainExtensions
    {
        // Validation avec plusieurs règles
        public static async Task<PipeAsync<T>> Validate<T>(
            this Task<PipeAsync<T>> pipeTask,
            params (Func<T, bool> Predicate, string Message)[] rules)
        {
            var p = await pipeTask.ConfigureAwait(false);
            var v = await p.UnwrapAsync().ConfigureAwait(false);

            foreach (var (predicate, message) in rules)
            {
                if (!predicate(v))
                {
                    var ex = new InvalidOperationException(message);
                    return await PipeAsync.From(default(T)!)
                        .EnsureAsync(_ => false, $"{ex.GetType().Name}: {ex.Message}")
                        .ConfigureAwait(false);
                }
            }

            return p;
        }

        // MapAsync sur Task<PipeAsync<T>>
        public static async Task<PipeAsync<TOut>> MapAsync<TIn, TOut>(
            this Task<PipeAsync<TIn>> pipeTask,
            Func<TIn, Task<TOut>> mapper,
            string? name = null)
        {
            var p = await pipeTask.ConfigureAwait(false);
            return await p.MapAsync(mapper, name).ConfigureAwait(false);
        }

        public static Task<PipeAsync<TOut>> MapAsync<TIn, TOut>(
            this Task<PipeAsync<TIn>> pipeTask,
            Func<TIn, TOut> mapper,
            string? name = null)
            => pipeTask.MapAsync(t => Task.FromResult(mapper(t)), name);

        // Ensure sur Task<PipeAsync<T>>
        public static async Task<PipeAsync<T>> EnsureAsync<T>(
            this Task<PipeAsync<T>> pipeTask,
            Func<T, bool> predicate,
            string message,
            string? name = null)
        {
            var p = await pipeTask.ConfigureAwait(false);
            return await p.EnsureAsync(predicate, message, name).ConfigureAwait(false);
        }
    }
}
