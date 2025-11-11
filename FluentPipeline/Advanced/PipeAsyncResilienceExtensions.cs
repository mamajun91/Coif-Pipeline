using System;
using System.Threading.Tasks;

namespace coif.FluentPipeline.Advanced
{
    using coif.FluentPipeline.Core;

    public static class PipeAsyncResilienceExtensions
    {
        public static async Task<PipeAsync<T>> WithTimeout<T>(
            this Task<PipeAsync<T>> pipeTask,
            TimeSpan timeout)
        {
            var delayTask = Task.Delay(timeout);
            var completed = await Task.WhenAny(pipeTask, delayTask).ConfigureAwait(false);

            if (completed == delayTask)
            {
                return new PipeAsync<T>(
                    default!,
                    new TimeoutException($"Opération dépassée ({timeout.TotalSeconds}s).")
                );
            }

            return await pipeTask.ConfigureAwait(false);
        }

        public static async Task<PipeAsync<T>> WithRetry<T>(
            this Func<Task<PipeAsync<T>>> pipeFactory,
            int attempts,
            TimeSpan delay)
        {
            PipeAsync<T>? result = null;

            for (int i = 0; i < attempts; i++)
            {
                result = await pipeFactory().ConfigureAwait(false);

                if (result.IsOk)
                {
                    if (i > 0)
                        Console.WriteLine($"Succès après {i + 1} tentatives.");
                    return result;
                }

                Console.WriteLine($"Tentative {i + 1}/{attempts} échouée : {result.Error?.Message}");
                if (i < attempts - 1)
                    await Task.Delay(delay).ConfigureAwait(false);
            }

            return result!;
        }

        public static async Task<PipeAsync<T>> WithRetryAndTimeout<T>(
            this Func<Task<PipeAsync<T>>> pipeFactory,
            int attempts,
            TimeSpan retryDelay,
            TimeSpan timeout)
        {
            PipeAsync<T>? result = null;

            for (int i = 0; i < attempts; i++)
            {
                var attempt = await pipeFactory()
                    .WithTimeout(timeout)
                    .ConfigureAwait(false);

                if (attempt.IsOk)
                {
                    if (i > 0)
                        Console.WriteLine($"Succès après {i + 1} tentatives.");
                    return attempt;
                }

                Console.WriteLine($"Tentative {i + 1}/{attempts} échouée : {attempt.Error?.Message}");
                result = attempt;

                if (i < attempts - 1)
                {
                    Console.WriteLine($"Nouvelle tentative dans {retryDelay.TotalSeconds}s...");
                    await Task.Delay(retryDelay).ConfigureAwait(false);
                }
            }

            Console.WriteLine("Toutes les tentatives ont échoué.");
            return result!;
        }
    }
}
