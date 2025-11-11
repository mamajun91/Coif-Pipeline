using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace coif.FluentPipeline.Advanced
{
    using coif.FluentPipeline.Core;

    public static class PipeAsyncMetricsExtensions
    {
        public static async Task<PipeAsync<T>> WithMetrics<T>(
            this Task<PipeAsync<T>> pipeTask,
            string label,
            Action<string, TimeSpan, bool>? onComplete = null)
        {
            var stopwatch = Stopwatch.StartNew();

            var result = await pipeTask.ConfigureAwait(false);
            stopwatch.Stop();

            bool success = result.IsOk;
            onComplete?.Invoke(label, stopwatch.Elapsed, success);

            Console.WriteLine(success
                ? $"[METRICS] {label} réussi en {stopwatch.ElapsedMilliseconds} ms"
                : $"[METRICS] {label} échoué ({result.Error?.Message}) en {stopwatch.ElapsedMilliseconds} ms");

            return result;
        }
    }
}
