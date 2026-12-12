using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using System.ComponentModel;

namespace SandevLibrary.FilesExtensions.Excel.Processing
{
    /// <summary>
    /// Processes an enumerable incrementally in bounded batches.
    /// Each callback receives a stable list that will not be cleared or reused afterward.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Advanced)]
    public static class ExcelBatchProcessor
    {
        public static async Task<ExcelBatchResult> ProcessAsync<T>(
            IEnumerable<T> source,
            Func<IReadOnlyList<T>, CancellationToken, Task> processBatch,
            ExcelBatchOptions? options = null,
            IProgress<ExcelProgressInfo>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (processBatch == null) throw new ArgumentNullException(nameof(processBatch));

            options ??= new ExcelBatchOptions();
            ValidateOptions(options);

            int totalItems = source switch
            {
                ICollection<T> collection => collection.Count,
                IReadOnlyCollection<T> readOnlyCollection => readOnlyCollection.Count,
                _ => -1
            };

            int totalBatches = totalItems < 0
                ? -1
                : (int)Math.Ceiling(totalItems / (double)options.BatchSize);

            var result = new ExcelBatchResult { TotalItems = totalItems };
            var batch = new List<T>(options.BatchSize);
            int batchNumber = 0;
            int firstItemNumber = 1;
            bool stoppedEarly = false;

            async Task FlushBatchAsync()
            {
                if (batch.Count == 0)
                    return;

                batchNumber++;
                List<T> currentBatch = batch;
                batch = new List<T>(options.BatchSize);

                bool callbackStarted = false;
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    callbackStarted = true;
                    await processBatch(currentBatch, cancellationToken).ConfigureAwait(false);

                    result.CompletedBatches++;
                    result.SucceededItems += currentBatch.Count;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    result.IsCancelled = true;
                    throw;
                }
                catch (Exception exception)
                {
                    result.FailedBatches++;
                    result.FailedItems += currentBatch.Count;

                    string message = $"Batch {batchNumber} failed: {exception.Message}";
                    if (options.MaxRetainedErrors > result.Errors.Count)
                        result.Errors.Add(message);
                    else
                        result.OmittedErrorCount++;

                    if (options.MaxRetainedBatchErrors > result.BatchErrors.Count)
                    {
                        result.BatchErrors.Add(new ExcelBatchError
                        {
                            BatchNumber = batchNumber,
                            FirstItemNumber = firstItemNumber,
                            ItemCount = currentBatch.Count,
                            Message = exception.Message,
                            ExceptionType = exception.GetType().FullName ?? exception.GetType().Name
                        });
                    }
                    else
                    {
                        result.OmittedBatchErrorCount++;
                    }
                }
                finally
                {
                    if (callbackStarted)
                    {
                        result.ProcessedItems += currentBatch.Count;
                        progress?.Report(new ExcelProgressInfo
                        {
                            ProcessedItems = result.ProcessedItems,
                            TotalItems = totalItems,
                            CompletedBatches = result.CompletedBatches,
                            FailedBatches = result.FailedBatches,
                            TotalBatches = totalBatches,
                            CurrentBatchNumber = batchNumber,
                            SucceededItems = result.SucceededItems,
                            FailedItems = result.FailedItems
                        });

                        firstItemNumber += currentBatch.Count;
                    }
                }
            }

            try
            {
                foreach (T item in source)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    batch.Add(item);

                    if (batch.Count >= options.BatchSize)
                    {
                        await FlushBatchAsync().ConfigureAwait(false);

                        if (options.StopOnBatchError && result.FailedBatches > 0)
                        {
                            stoppedEarly = true;
                            break;
                        }
                    }
                }

                if (!stoppedEarly)
                    await FlushBatchAsync().ConfigureAwait(false);

                result.StoppedOnBatchError = stoppedEarly;
                result.IsSourceCompleted = !stoppedEarly;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                result.IsCancelled = true;
                result.IsSourceCompleted = false;
            }

            return result;
        }

        private static void ValidateOptions(ExcelBatchOptions options)
        {
            if (options.BatchSize < 1)
                throw new ArgumentOutOfRangeException(nameof(options.BatchSize));

            if (options.MaxRetainedErrors < 0)
                throw new ArgumentOutOfRangeException(nameof(options.MaxRetainedErrors));

            if (options.MaxRetainedBatchErrors < 0)
                throw new ArgumentOutOfRangeException(nameof(options.MaxRetainedBatchErrors));

            if (options.ProgressIntervalRows < 0)
                throw new ArgumentOutOfRangeException(nameof(options.ProgressIntervalRows));
        }
    }
}
