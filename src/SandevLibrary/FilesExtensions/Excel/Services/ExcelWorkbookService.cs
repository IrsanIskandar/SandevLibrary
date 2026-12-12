using ClosedXML.Excel;
using SandevLibrary.FilesExtensions.Excel.Attributes;
using SandevLibrary.FilesExtensions.Excel.Internal;
using SandevLibrary.FilesExtensions.Excel.Extensions;
using SandevLibrary.FilesExtensions.Excel.Mapping;
using SandevLibrary.FilesExtensions.Excel.Options;
using SandevLibrary.FilesExtensions.Excel.Performance;
using SandevLibrary.FilesExtensions.Excel.Results;
using SandevLibrary.FilesExtensions.Excel.Validation;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Threading;
using SandevLibrary.FilesExtensions.Excel.Processing;

namespace SandevLibrary.FilesExtensions.Excel.Services
{
    /// <summary>
    /// Public facade for ClosedXML-based Excel import and export.
    /// Supports strongly typed models, DataTable, DataSet, Stream, byte[], and file paths.
    /// </summary>
    public static class ExcelWorkbookService
    {
        public static ExcelImportResult<T> Import<T>(
            Stream stream,
            ExcelImportOptions? options = null,
            IExcelRowValidator<T>? validator = null)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            options ??= new ExcelImportOptions();
            ValidateImportOptions(options);
            using XLWorkbook workbook = OpenWorkbook(stream, options.Performance.ResourceLimits);
            ValidateWorksheetCount(workbook, options.Performance.ResourceLimits);
            IXLWorksheet worksheet = ExcelWorksheetHelper.SelectWorksheet(
                workbook, options.WorksheetName, options.WorksheetIndex);

            return ImportWorksheet<T>(worksheet, options, validator);
        }

        public static ExcelImportResult<T> Import<T>(
            byte[] content,
            ExcelImportOptions? options = null,
            IExcelRowValidator<T>? validator = null)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            using var stream = new MemoryStream(content, writable: false);
            return Import<T>(stream, options, validator);
        }

        public static ExcelImportResult<T> Import<T>(
            string filePath,
            ExcelImportOptions? options = null,
            IExcelRowValidator<T>? validator = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path is required.", nameof(filePath));

            var info = new FileInfo(filePath);
            if (!info.Exists) throw new FileNotFoundException("Excel file was not found.", filePath);

            options ??= new ExcelImportOptions();
            ValidateImportOptions(options);

            if (options.Performance.ResourceLimits.MaxFileSizeBytes.HasValue &&
                info.Length > options.Performance.ResourceLimits.MaxFileSizeBytes.Value)
                throw new InvalidDataException("Excel file exceeds the configured maximum file size.");

            using XLWorkbook workbook = ExcelWorkbookFactory.Open(filePath);
            ValidateWorksheetCount(workbook, options.Performance.ResourceLimits);
            IXLWorksheet worksheet = ExcelWorksheetHelper.SelectWorksheet(
                workbook, options.WorksheetName, options.WorksheetIndex);

            return ImportWorksheet<T>(worksheet, options, validator);
        }


        /// <summary>
        /// Imports a worksheet and forwards valid models to a callback in bounded batches.
        /// Unlike Import&lt;T&gt;, this method does not retain all imported models in memory.
        /// ClosedXML still loads the workbook itself into memory.
        /// </summary>
        public static async Task<ExcelImportBatchResult> ImportBatchesAsync<T>(
            Stream stream,
            Func<IReadOnlyList<T>, CancellationToken, Task> processBatch,
            ExcelImportOptions? importOptions = null,
            ExcelBatchOptions? batchOptions = null,
            IExcelRowValidator<T>? validator = null,
            IProgress<ExcelProgressInfo>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            if (processBatch == null) throw new ArgumentNullException(nameof(processBatch));

            importOptions ??= new ExcelImportOptions();
            batchOptions ??= new ExcelBatchOptions
            {
                BatchSize = importOptions.Performance?.ImportBatchSize ?? 500
            };

            ValidateImportOptions(importOptions);
            ValidateBatchOptions(batchOptions);
            using XLWorkbook workbook = OpenWorkbook(stream, importOptions.Performance.ResourceLimits);
            ValidateWorksheetCount(workbook, importOptions.Performance.ResourceLimits);

            IXLWorksheet worksheet = ExcelWorksheetHelper.SelectWorksheet(
                workbook, importOptions.WorksheetName, importOptions.WorksheetIndex);

            return await ImportWorksheetInBatchesAsync<T>(
                worksheet, processBatch, importOptions, batchOptions,
                validator, progress, cancellationToken).ConfigureAwait(false);
        }


        /// <summary>Byte-array overload of ImportBatchesAsync.</summary>
        public static async Task<ExcelImportBatchResult> ImportBatchesAsync<T>(
            byte[] content,
            Func<IReadOnlyList<T>, CancellationToken, Task> processBatch,
            ExcelImportOptions? importOptions = null,
            ExcelBatchOptions? batchOptions = null,
            IExcelRowValidator<T>? validator = null,
            IProgress<ExcelProgressInfo>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            using var stream = new MemoryStream(content, writable: false);
            return await ImportBatchesAsync(
                stream, processBatch, importOptions, batchOptions,
                validator, progress, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>File-path overload of ImportBatchesAsync.</summary>
        public static async Task<ExcelImportBatchResult> ImportBatchesAsync<T>(
            string filePath,
            Func<IReadOnlyList<T>, CancellationToken, Task> processBatch,
            ExcelImportOptions? importOptions = null,
            ExcelBatchOptions? batchOptions = null,
            IExcelRowValidator<T>? validator = null,
            IProgress<ExcelProgressInfo>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path is required.", nameof(filePath));
            if (processBatch == null)
                throw new ArgumentNullException(nameof(processBatch));

            var fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
                throw new FileNotFoundException("Excel file was not found.", filePath);

            importOptions ??= new ExcelImportOptions();
            batchOptions ??= new ExcelBatchOptions
            {
                BatchSize = importOptions.Performance?.ImportBatchSize ?? 500
            };

            ValidateImportOptions(importOptions);
            ValidateBatchOptions(batchOptions);

            long? maximumFileSize = importOptions.Performance.ResourceLimits.MaxFileSizeBytes;
            if (maximumFileSize.HasValue && fileInfo.Length > maximumFileSize.Value)
                throw new InvalidDataException("Excel file exceeds the configured maximum file size.");

            using XLWorkbook workbook = ExcelWorkbookFactory.Open(filePath);
            ValidateWorksheetCount(workbook, importOptions.Performance.ResourceLimits);

            IXLWorksheet worksheet = ExcelWorksheetHelper.SelectWorksheet(
                workbook, importOptions.WorksheetName, importOptions.WorksheetIndex);

            return await ImportWorksheetInBatchesAsync<T>(
                worksheet, processBatch, importOptions, batchOptions,
                validator, progress, cancellationToken).ConfigureAwait(false);
        }


        /// <summary>Imports every worksheet into a DataSet using the first row as headers by default.</summary>
        public static DataSet ImportDataSet(Stream stream, bool firstRowAsHeader = true)
        {
            return ImportDataSet(stream, firstRowAsHeader, null);
        }

        /// <summary>Imports every worksheet using caller-configured resource limits.</summary>
        public static DataSet ImportDataSet(
            Stream stream,
            bool firstRowAsHeader,
            ExcelResourceLimits? resourceLimits)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            ExcelResourceLimits limits = resourceLimits ?? new ExcelResourceLimits();
            ValidateResourceLimits(limits);

            using XLWorkbook workbook = OpenWorkbook(stream, limits);
            ValidateWorksheetCount(workbook, limits);

            var dataSet = new DataSet();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (IXLWorksheet worksheet in workbook.Worksheets)
                dataSet.Tables.Add(WorksheetToDataTable(worksheet, firstRowAsHeader, names, limits));

            return dataSet;
        }

        public static DataSet ImportDataSet(byte[] content, bool firstRowAsHeader = true)
        {
            return ImportDataSet(content, firstRowAsHeader, null);
        }

        public static DataSet ImportDataSet(
            byte[] content,
            bool firstRowAsHeader,
            ExcelResourceLimits? resourceLimits)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            using var stream = new MemoryStream(content, writable: false);
            return ImportDataSet(stream, firstRowAsHeader, resourceLimits);
        }

        public static DataSet ImportDataSet(string filePath, bool firstRowAsHeader = true)
        {
            return ImportDataSet(filePath, firstRowAsHeader, null);
        }

        public static DataSet ImportDataSet(
            string filePath,
            bool firstRowAsHeader,
            ExcelResourceLimits? resourceLimits)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path is required.", nameof(filePath));

            var info = new FileInfo(filePath);
            if (!info.Exists)
                throw new FileNotFoundException("Excel file was not found.", filePath);

            ExcelResourceLimits limits = resourceLimits ?? new ExcelResourceLimits();
            ValidateResourceLimits(limits);

            if (limits.MaxFileSizeBytes.HasValue && info.Length > limits.MaxFileSizeBytes.Value)
                throw new InvalidDataException("Excel file exceeds the configured maximum file size.");

            using XLWorkbook workbook = ExcelWorkbookFactory.Open(filePath);
            ValidateWorksheetCount(workbook, limits);

            var dataSet = new DataSet();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (IXLWorksheet worksheet in workbook.Worksheets)
                dataSet.Tables.Add(WorksheetToDataTable(worksheet, firstRowAsHeader, names, limits));

            return dataSet;
        }

        public static MemoryStream ExportToStream<T>(
            IEnumerable<T> data,
            ExcelExportOptions? options = null)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            options ??= new ExcelExportOptions();
            if (options.Performance == null || options.Performance.ResourceLimits == null)
                throw new ArgumentException("Performance and ResourceLimits cannot be null.", nameof(options));

            ValidateExportOptions(options);
            if (options.Performance.ResourceLimits.MaxWorksheets < 1)
                throw new InvalidDataException("Export exceeds the configured maximum worksheet count.");

            using var workbook = new XLWorkbook();
            WriteModelsWorksheet(workbook, data, options, options.WorksheetName ?? typeof(T).Name, 1);

            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return stream;
        }

        public static byte[] ExportToBytes<T>(
            IEnumerable<T> data,
            ExcelExportOptions? options = null)
        {
            using MemoryStream stream = ExportToStream(data, options);
            return stream.ToArray();
        }

        public static void Export<T>(
            IEnumerable<T> data,
            string filePath,
            ExcelExportOptions? options = null)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            options ??= new ExcelExportOptions();
            SaveWorkbook(() => ExportToStream(data, options), filePath, options.OverwriteExistingFile);
        }

        public static MemoryStream ExportToStream(DataTable table, ExcelExportOptions? options = null)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            return ExportToStream(table.ToDataSet(), options);
        }

        public static byte[] ExportToBytes(DataTable table, ExcelExportOptions? options = null)
        {
            using MemoryStream stream = ExportToStream(table, options);
            return stream.ToArray();
        }

        public static void Export(DataTable table, string filePath, ExcelExportOptions? options = null)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            options ??= new ExcelExportOptions();
            SaveWorkbook(() => ExportToStream(table, options), filePath, options.OverwriteExistingFile);
        }

        public static MemoryStream ExportToStream(DataSet dataSet, ExcelExportOptions? options = null)
        {
            if (dataSet == null) throw new ArgumentNullException(nameof(dataSet));
            options ??= new ExcelExportOptions();
            ValidateExportOptions(options);

            using var workbook = new XLWorkbook();
            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int worksheetIndex = 0;
            ExcelResourceLimits limits = options.Performance.ResourceLimits;

            foreach (DataTable table in dataSet.Tables)
            {
                if (table.Columns.Count == 0 ||
                    (!options.IncludeEmptyTables && table.Rows.Count == 0))
                    continue;

                int maximumRows = Math.Min(
                    Math.Min(options.MaxRowsPerWorksheet ?? limits.MaxRows, limits.MaxRows),
                    1_048_576 - (options.IncludeHeader ? 1 : 0));

                if (table.Columns.Count > limits.MaxColumns)
                    throw new InvalidDataException(
                        $"Table '{table.TableName}' exceeds the configured maximum of {limits.MaxColumns} columns.");

                if (table.Rows.Count > maximumRows)
                    throw new InvalidDataException(
                        $"Table '{table.TableName}' exceeds the configured maximum of {maximumRows} rows.");

                long tableCells =
                    ((long)table.Rows.Count + (options.IncludeHeader ? 1L : 0L)) *
                    table.Columns.Count;
                if (limits.MaxCells > 0 && tableCells > limits.MaxCells)
                    throw new InvalidDataException(
                        $"Table '{table.TableName}' exceeds the configured maximum of {limits.MaxCells} cells.");

                if (worksheetIndex + 1 > limits.MaxWorksheets)
                    throw new InvalidDataException(
                        $"Export exceeds the configured maximum of {limits.MaxWorksheets} worksheets.");

                worksheetIndex++;
                string name = ExcelWorksheetHelper.CreateUniqueName(
                    worksheetIndex == 1 && !string.IsNullOrWhiteSpace(options.WorksheetName)
                        ? options.WorksheetName
                        : table.TableName,
                    usedNames,
                    worksheetIndex);

                IXLWorksheet worksheet = workbook.Worksheets.Add(name);
                int row = 1;

                if (options.IncludeHeader)
                {
                    for (int col = 0; col < table.Columns.Count; col++)
                        worksheet.Cell(row, col + 1).Value = table.Columns[col].ColumnName;
                    row++;
                }

                foreach (DataRow dataRow in table.Rows)
                {
                    for (int col = 0; col < table.Columns.Count; col++)
                        ExcelCellWriter.Write(
                            worksheet.Cell(row, col + 1),
                            dataRow[col] == DBNull.Value ? null : dataRow[col],
                            options.Culture,
                            options.DateFormat,
                            options.TimeFormat);
                    row++;
                }

                int lastRow = Math.Max(1, row - 1);
                ExcelWorksheetHelper.ApplyExportLayout(
                    worksheet, lastRow, table.Columns.Count, options);
            }

            if (worksheetIndex == 0)
            {
                if (limits.MaxWorksheets < 1)
                    throw new InvalidDataException("Export exceeds the configured maximum worksheet count.");

                workbook.Worksheets.Add(ExcelWorksheetHelper.CreateUniqueName("Sheet1", usedNames, 1));
            }

            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return stream;
        }

        public static byte[] ExportToBytes(DataSet dataSet, ExcelExportOptions? options = null)
        {
            using MemoryStream stream = ExportToStream(dataSet, options);
            return stream.ToArray();
        }

        public static void Export(DataSet dataSet, string filePath, ExcelExportOptions? options = null)
        {
            if (dataSet == null) throw new ArgumentNullException(nameof(dataSet));
            options ??= new ExcelExportOptions();
            SaveWorkbook(() => ExportToStream(dataSet, options), filePath, options.OverwriteExistingFile);
        }

        public static ExcelExportResult ExportWithResult(
            DataSet dataSet,
            string filePath,
            ExcelExportOptions? options = null)
        {
            try
            {
                options ??= new ExcelExportOptions();
                using MemoryStream stream = ExportToStream(dataSet, options);
                SaveStream(stream, filePath, options.OverwriteExistingFile);
                return new ExcelExportResult
                {
                    IsSuccess = true,
                    OutputPath = ExcelWorkbookFactory.NormalizeOutputPath(filePath),
                    WorksheetCount = CountExportableTables(dataSet, options),
                    ExportedRows = CountExportableRows(dataSet, options)
                };
            }
            catch (Exception exception)
            {
                return new ExcelExportResult
                {
                    IsSuccess = false,
                    OutputPath = filePath,
                    ErrorMessage = exception.Message
                };
            }
        }


        private static async Task<ExcelImportBatchResult> ImportWorksheetInBatchesAsync<T>(
            IXLWorksheet worksheet,
            Func<IReadOnlyList<T>, CancellationToken, Task> processBatch,
            ExcelImportOptions options,
            ExcelBatchOptions batchOptions,
            IExcelRowValidator<T>? validator,
            IProgress<ExcelProgressInfo>? progress,
            CancellationToken cancellationToken)
        {
            if (batchOptions.BatchSize < 1)
                throw new ArgumentOutOfRangeException(nameof(batchOptions.BatchSize));
            if (batchOptions.ProgressIntervalRows < 0)
                throw new ArgumentOutOfRangeException(nameof(batchOptions.ProgressIntervalRows));

            var result = new ExcelImportBatchResult();
            IXLRange? usedRange = worksheet.RangeUsed();
            if (usedRange == null)
            {
                result.IsSourceCompleted = true;
                return result;
            }

            int lastRow = usedRange.RangeAddress.LastAddress.RowNumber;
            int lastUsedColumn = usedRange.RangeAddress.LastAddress.ColumnNumber;
            int firstColumn = options.StartColumn;
            int lastColumn = options.EndColumn ?? lastUsedColumn;

            if (lastColumn < firstColumn)
            {
                result.IsSourceCompleted = true;
                return result;
            }

            ExcelResourceLimits limits = options.Performance.ResourceLimits;
            int columnCount = lastColumn - firstColumn + 1;

            if (columnCount > limits.MaxColumns)
                throw new InvalidDataException("Worksheet exceeds the configured maximum column count.");

            int headerRow = options.HeaderRow;
            int firstDataRow = options.DataStartRow ?? (options.HasHeader ? headerRow + 1 : 1);

            if (firstColumn < 1 || firstDataRow < 1 || (options.HasHeader && headerRow < 1))
                throw new ArgumentOutOfRangeException(nameof(options), "Row and column indexes must be positive.");

            long estimatedCells = (long)Math.Max(0, lastRow - firstDataRow + 1) * columnCount;
            if (limits.MaxCells > 0 && estimatedCells > limits.MaxCells)
                throw new InvalidDataException("Worksheet exceeds the configured maximum cell count.");

            var headers = new List<string>(columnCount);
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                string header = options.HasHeader
                    ? worksheet.Cell(headerRow, column).GetFormattedString(options.Culture).Trim()
                    : ExcelWorksheetHelper.GetColumnLetter(column);
                headers.Add(header);
            }

            IReadOnlyDictionary<int, PropertyInfo> columnMap;
            try
            {
                columnMap = ExcelColumnResolver.Resolve<T>(headers, options);
            }
            catch (Exception exception)
            {
                AddBatchImportError(result, new ExcelImportError
                {
                    RowNumber = options.HasHeader ? headerRow : 0,
                    Code = "COLUMN_MAPPING_FAILED",
                    Message = exception.Message
                }, limits);
                result.FailedRows++;
                return result;
            }

            List<ExcelImportError> missingHeaders = FindMissingRequiredHeaders<T>(
                headers, columnMap, options, headerRow);

            if (missingHeaders.Count > 0)
            {
                if (options.FailIfRequiredColumnMissing)
                {
                    foreach (ExcelImportError error in missingHeaders)
                        AddBatchImportError(result, error, limits);
                    result.FailedRows += missingHeaders.Count;
                    return result;
                }

                foreach (ExcelImportError error in missingHeaders)
                    AddBatchImportWarning(result, new ExcelImportWarning
                    {
                        RowNumber = error.RowNumber,
                        ColumnName = error.ColumnName,
                        Message = error.Message
                    }, limits);
            }

            var duplicateDetector = new ExcelDuplicateDetector<T>(options.DuplicateDetection);
            int maxRows = Math.Min(options.MaxRows ?? limits.MaxRows, limits.MaxRows);
            int processedRows = 0;
            int estimatedTotal = Math.Max(0, lastRow - firstDataRow + 1);
            if (estimatedTotal == 0)
                result.IsSourceCompleted = true;

            int rowsScanned = 0;
            int lastReportedRows = -1;
            var batch = new List<T>(batchOptions.BatchSize);
            int batchNumber = 0;
            int firstBatchExcelRow = 0;

            void ReportImportProgress(int currentBatchNumber)
            {
                if (rowsScanned == lastReportedRows)
                    return;

                lastReportedRows = rowsScanned;
                progress?.Report(new ExcelProgressInfo
                {
                    ProcessedItems = rowsScanned,
                    TotalItems = estimatedTotal,
                    CompletedBatches = result.CompletedBatches,
                    FailedBatches = result.FailedBatches,
                    TotalBatches = -1,
                    CurrentBatchNumber = currentBatchNumber,
                    SucceededItems = result.CallbackSucceededRows,
                    FailedItems = result.FailedRows + result.BatchFailedRows
                });
            }

            async Task FlushAsync()
            {
                if (batch.Count == 0)
                    return;

                batchNumber++;
                List<T> currentBatch = batch;
                batch = new List<T>(batchOptions.BatchSize);

                bool callbackStarted = false;
                bool batchSucceeded = false;
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    callbackStarted = true;
                    await processBatch(currentBatch, cancellationToken).ConfigureAwait(false);
                    result.CompletedBatches++;
                    result.CallbackSucceededRows += currentBatch.Count;
                    batchSucceeded = true;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    result.IsCancelled = true;
                    throw;
                }
                catch (Exception exception)
                {
                    result.FailedBatches++;
                    result.BatchFailedRows += currentBatch.Count;
                    if (limits.MaxRetainedBatchErrors > result.BatchErrors.Count)
                    {
                        result.BatchErrors.Add(new ExcelBatchError
                        {
                            BatchNumber = batchNumber,
                            FirstItemNumber = firstBatchExcelRow,
                            ItemCount = currentBatch.Count,
                            Message = exception.Message,
                            ExceptionType = exception.GetType().FullName ?? exception.GetType().Name
                        });
                    }
                    else
                    {
                        result.OmittedBatchErrorCount++;
                    }

                    AddBatchImportError(result, new ExcelImportError
                    {
                        RowNumber = firstBatchExcelRow,
                        Code = "BATCH_PROCESSING_FAILED",
                        Message = $"Batch {batchNumber} failed ({currentBatch.Count} valid rows): {exception.Message}"
                    }, limits);
                }
                finally
                {
                    if (callbackStarted)
                    {
                        result.ProcessedItems += currentBatch.Count;
                        ReportImportProgress(batchNumber);
                    }
                }
            }

            try
            {
                for (int excelRow = firstDataRow; excelRow <= lastRow; excelRow++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    rowsScanned++;

                    if (batchOptions.ProgressIntervalRows > 0 &&
                        rowsScanned % batchOptions.ProgressIntervalRows == 0)
                        ReportImportProgress(batchNumber);

                    var values = new object?[headers.Count];
                    bool rowHasValue = false;

                    for (int column = firstColumn; column <= lastColumn; column++)
                    {
                        object? value = ExcelCellReader.Read(worksheet.Cell(excelRow, column), options);
                        int valueIndex = column - firstColumn;
                        values[valueIndex] = value;

                        if (value != null && value != DBNull.Value &&
                            !(value is string text && string.IsNullOrWhiteSpace(text)))
                            rowHasValue = true;
                    }

                    if (options.SkipEmptyRows && !rowHasValue)
                        continue;

                    if (processedRows >= maxRows)
                    {
                        AddBatchImportWarning(result, new ExcelImportWarning
                        {
                            RowNumber = excelRow,
                            Message = $"Import stopped at the configured maximum of {maxRows} data rows."
                        }, limits);
                        result.IsTruncated = true;
                        break;
                    }

                    processedRows++;
                    result.TotalRows++;

                    var rowErrors = new List<ExcelImportError>();
                    T? model = ExcelObjectMapper.Map<T>(
                        columnMap, values, options, excelRow, rowErrors);

                    if (model != null && rowErrors.Count == 0)
                    {
                        ExcelValidationResult validation = ExcelRowValidationEngine.Validate(
                            model, excelRow, options, validator);

                        foreach (ExcelValidationError validationError in validation.Details)
                        {
                            rowErrors.Add(new ExcelImportError
                            {
                                RowNumber = excelRow,
                                ColumnName = validationError.PropertyName,
                                Code = validationError.Code,
                                Message = validationError.Message
                            });
                        }

                        if (validation.Details.Count == 0)
                        {
                            foreach (string message in validation.Errors)
                            {
                                rowErrors.Add(new ExcelImportError
                                {
                                    RowNumber = excelRow,
                                    Code = "CUSTOM_VALIDATION",
                                    Message = message
                                });
                            }
                        }

                        if (rowErrors.Count == 0 && duplicateDetector.IsEnabled &&
                            !duplicateDetector.Check(model, excelRow, out int? firstRow))
                        {
                            rowErrors.Add(new ExcelImportError
                            {
                                RowNumber = excelRow,
                                Code = "DUPLICATE_ROW",
                                Message = $"Duplicate record. The first occurrence is at Excel row {firstRow}."
                            });
                        }
                    }

                    if (rowErrors.Count > 0 || model == null)
                    {
                        result.FailedRows++;
                        foreach (ExcelImportError error in rowErrors)
                            AddBatchImportError(result, error, limits);
                        continue;
                    }

                    result.SuccessRows++;
                    if (batch.Count == 0)
                        firstBatchExcelRow = excelRow;

                    batch.Add(model);

                    if (batch.Count >= batchOptions.BatchSize)
                    {
                        await FlushAsync().ConfigureAwait(false);
                        if (batchOptions.StopOnBatchError && result.FailedBatches > 0)
                            break;
                    }
                }

                bool stoppedOnBatchError = batchOptions.StopOnBatchError && result.FailedBatches > 0;
                if (!stoppedOnBatchError && !result.IsTruncated)
                    await FlushAsync().ConfigureAwait(false);

                result.IsSourceCompleted = !stoppedOnBatchError && !result.IsTruncated;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                result.IsCancelled = true;
                result.IsSourceCompleted = false;
            }

            ReportImportProgress(batchNumber);
            return result;
        }

        private static void AddBatchImportError(
            ExcelImportBatchResult result,
            ExcelImportError error,
            ExcelResourceLimits limits)
        {
            if (limits.MaxRetainedErrors > result.Errors.Count)
                result.Errors.Add(error);
            else
                result.OmittedErrorCount++;
        }

        private static void AddBatchImportWarning(
            ExcelImportBatchResult result,
            ExcelImportWarning warning,
            ExcelResourceLimits limits)
        {
            if (limits.MaxRetainedWarnings > result.Warnings.Count)
                result.Warnings.Add(warning);
            else
                result.OmittedWarningCount++;
        }

        private static void AddImportError<T>(
            ExcelImportResult<T> result,
            ExcelImportError error,
            ExcelResourceLimits limits)
        {
            if (limits.MaxRetainedErrors > result.Errors.Count)
                result.Errors.Add(error);
            else
                result.OmittedErrorCount++;
        }

        private static void AddImportWarning<T>(
            ExcelImportResult<T> result,
            ExcelImportWarning warning,
            ExcelResourceLimits limits)
        {
            if (limits.MaxRetainedWarnings > result.Warnings.Count)
                result.Warnings.Add(warning);
            else
                result.OmittedWarningCount++;
        }

        private static void AddImportError(
            IList<ExcelImportError> errors,
            ExcelImportError error,
            ExcelResourceLimits limits)
        {
            if (limits.MaxRetainedErrors > 0 &&
                errors.Count < limits.MaxRetainedErrors)
                errors.Add(error);
        }

        private static void AddImportWarning(
            IList<ExcelImportWarning> warnings,
            ExcelImportWarning warning,
            ExcelResourceLimits limits)
        {
            if (limits.MaxRetainedWarnings > 0 &&
                warnings.Count < limits.MaxRetainedWarnings)
                warnings.Add(warning);
        }

        private static ExcelImportResult<T> ImportWorksheet<T>(
            IXLWorksheet worksheet,
            ExcelImportOptions options,
            IExcelRowValidator<T>? validator)
        {
            var result = new ExcelImportResult<T>();
            IXLRange? usedRange = worksheet.RangeUsed();

            if (usedRange == null)
                return result;

            int lastRow = usedRange.RangeAddress.LastAddress.RowNumber;
            int lastUsedColumn = usedRange.RangeAddress.LastAddress.ColumnNumber;
            int firstColumn = options.StartColumn;
            int lastColumn = options.EndColumn ?? lastUsedColumn;

            if (lastColumn < firstColumn)
                return result;

            int columnCount = lastColumn - firstColumn + 1;
            if (columnCount > options.Performance.ResourceLimits.MaxColumns)
                throw new InvalidDataException("Worksheet exceeds the configured maximum column count.");

            int headerRow = options.HeaderRow;
            int firstDataRow = options.DataStartRow ?? (options.HasHeader ? headerRow + 1 : 1);

            if (firstColumn < 1 || firstDataRow < 1 || (options.HasHeader && headerRow < 1))
                throw new ArgumentOutOfRangeException(nameof(options), "Row and column indexes must be positive.");

            long estimatedCells = (long)Math.Max(0, lastRow - firstDataRow + 1) * columnCount;
            if (options.Performance.ResourceLimits.MaxCells > 0 &&
                estimatedCells > options.Performance.ResourceLimits.MaxCells)
                throw new InvalidDataException("Worksheet exceeds the configured maximum cell count.");

            var headers = new List<string>();
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                string header = options.HasHeader
                    ? worksheet.Cell(headerRow, column).GetFormattedString(options.Culture).Trim()
                    : ExcelWorksheetHelper.GetColumnLetter(column);
                headers.Add(header);
            }

            IReadOnlyDictionary<int, PropertyInfo> columnMap;
            try
            {
                columnMap = ExcelColumnResolver.Resolve<T>(headers, options);
            }
            catch (Exception exception)
            {
                AddImportError(result, new ExcelImportError
                {
                    RowNumber = options.HasHeader ? headerRow : 0,
                    Code = "COLUMN_MAPPING_FAILED",
                    Message = exception.Message
                }, options.Performance.ResourceLimits);
                return result;
            }

            List<ExcelImportError> missingHeaderErrors = FindMissingRequiredHeaders<T>(
                headers, columnMap, options, headerRow);

            if (missingHeaderErrors.Count > 0)
            {
                if (options.FailIfRequiredColumnMissing)
                {
                    foreach (ExcelImportError error in missingHeaderErrors)
                        AddImportError(result, error, options.Performance.ResourceLimits);
                    return result;
                }

                foreach (ExcelImportError error in missingHeaderErrors)
                    AddImportWarning(result, new ExcelImportWarning
                    {
                        RowNumber = error.RowNumber,
                        ColumnName = error.ColumnName,
                        Message = error.Message
                    }, options.Performance.ResourceLimits);
                result.WarningRows++;
            }

            var duplicateDetector = new ExcelDuplicateDetector<T>(options.DuplicateDetection);
            int maxRows = Math.Min(
                options.MaxRows ?? options.Performance.ResourceLimits.MaxRows,
                options.Performance.ResourceLimits.MaxRows);
            int processed = 0;

            for (int excelRow = firstDataRow; excelRow <= lastRow; excelRow++)
            {
                var values = new object?[headers.Count];
                bool rowHasValue = false;

                for (int column = firstColumn; column <= lastColumn; column++)
                {
                    object? value = ExcelCellReader.Read(worksheet.Cell(excelRow, column), options);
                    values[column - firstColumn] = value;

                    if (value != null && value != DBNull.Value &&
                        !(value is string text && string.IsNullOrWhiteSpace(text)))
                        rowHasValue = true;
                }

                if (options.SkipEmptyRows && !rowHasValue)
                    continue;

                if (processed >= maxRows)
                {
                    AddImportWarning(result, new ExcelImportWarning
                    {
                        RowNumber = excelRow,
                        Message = $"Import stopped at the configured maximum of {maxRows} data rows."
                    }, options.Performance.ResourceLimits);
                    result.IsTruncated = true;
                    result.WarningRows++;
                    break;
                }

                processed++;
                result.TotalRows++;

                var rowErrors = new List<ExcelImportError>();
                T? model = ExcelObjectMapper.Map<T>(
                    columnMap, values, options, excelRow, rowErrors);

                if (model != null && rowErrors.Count == 0)
                {
                    ExcelValidationResult validation = ExcelRowValidationEngine.Validate(
                        model, excelRow, options, validator);

                    foreach (ExcelValidationError validationError in validation.Details)
                    {
                        rowErrors.Add(new ExcelImportError
                        {
                            RowNumber = excelRow,
                            ColumnName = validationError.PropertyName,
                            Code = validationError.Code,
                            Message = validationError.Message
                        });
                    }

                    if (validation.Details.Count == 0)
                    {
                        foreach (string message in validation.Errors)
                        {
                            rowErrors.Add(new ExcelImportError
                            {
                                RowNumber = excelRow,
                                Code = "CUSTOM_VALIDATION",
                                Message = message
                            });
                        }
                    }

                    if (rowErrors.Count == 0 && duplicateDetector.IsEnabled &&
                        !duplicateDetector.Check(model, excelRow, out int? firstRow))
                    {
                        rowErrors.Add(new ExcelImportError
                        {
                            RowNumber = excelRow,
                            Code = "DUPLICATE_ROW",
                            Message = $"Duplicate record. The first occurrence is at Excel row {firstRow}."
                        });
                    }
                }

                var rowResult = new ExcelImportRow<T>
                {
                    RowNumber = excelRow,
                    Data = model,
                    Errors = rowErrors
                };

                if (options.IncludeRowDetails || options.Performance.RetainImportRowDetails)
                    result.Rows.Add(rowResult);

                foreach (ExcelImportError error in rowErrors)
                    AddImportError(result, error, options.Performance.ResourceLimits);

                if (rowErrors.Count == 0 && model != null)
                {
                    result.Data.Add(model);
                    result.SuccessRows++;
                }
                else
                {
                    result.FailedRows++;
                }
            }

            return result;
        }

        private static List<ExcelImportError> FindMissingRequiredHeaders<T>(
            IReadOnlyList<string> headers,
            IReadOnlyDictionary<int, PropertyInfo> columnMap,
            ExcelImportOptions options,
            int headerRow)
        {
            var missing = new List<ExcelImportError>();
            var mappedProperties = new HashSet<string>(
                columnMap.Values.Select(p => p.Name),
                StringComparer.OrdinalIgnoreCase);

            foreach (PropertyInfo property in typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                ExcelColumnAttribute? attribute = property.GetCustomAttribute<ExcelColumnAttribute>(true);
                bool dataAnnotationRequired =
                    property.GetCustomAttribute<System.ComponentModel.DataAnnotations.RequiredAttribute>(true) != null;
                bool explicitRequired = options.Columns.Any(m =>
                    m.Required && m.TargetProperty.Equals(property.Name, StringComparison.OrdinalIgnoreCase));

                if ((attribute?.Required == true || explicitRequired || dataAnnotationRequired) &&
                    !mappedProperties.Contains(property.Name))
                {
                    missing.Add(new ExcelImportError
                    {
                        RowNumber = headerRow,
                        ColumnName = attribute?.Name ?? property.Name,
                        Code = "REQUIRED_COLUMN_MISSING",
                        Message = $"Required column for property '{property.Name}' was not found."
                    });
                }
            }

            foreach (ExcelColumnMapping mapping in options.Columns.Where(m => m.Required))
            {
                bool found = headers.Any(h =>
                    ExcelColumnResolver.Normalize(h) == ExcelColumnResolver.Normalize(mapping.SourceColumn) ||
                    mapping.Aliases.Any(a =>
                        ExcelColumnResolver.Normalize(h) == ExcelColumnResolver.Normalize(a)));

                if (!found && !missing.Any(e =>
                    e.ColumnName?.Equals(mapping.SourceColumn, StringComparison.OrdinalIgnoreCase) == true))
                {
                    missing.Add(new ExcelImportError
                    {
                        RowNumber = headerRow,
                        ColumnName = mapping.SourceColumn,
                        Code = "REQUIRED_COLUMN_MISSING",
                        Message = $"Required source column '{mapping.SourceColumn}' was not found."
                    });
                }
            }

            return missing;
        }

        private static DataTable WorksheetToDataTable(
            IXLWorksheet worksheet,
            bool firstRowAsHeader,
            ISet<string> usedTableNames,
            ExcelResourceLimits limits)
        {
            string tableName = ExcelWorksheetHelper.CreateUniqueName(
                worksheet.Name, usedTableNames, usedTableNames.Count + 1);
            var table = new DataTable(tableName);
            IXLRange? used = worksheet.RangeUsed();

            if (used == null)
                return table;

            int firstColumn = used.RangeAddress.FirstAddress.ColumnNumber;
            int lastColumn = used.RangeAddress.LastAddress.ColumnNumber;
            if (lastColumn - firstColumn + 1 > 16_384)
                throw new InvalidDataException("Worksheet exceeds Excel's maximum column count.");
            int firstRow = used.RangeAddress.FirstAddress.RowNumber;
            int lastRow = used.RangeAddress.LastAddress.RowNumber;
            int dataStart = firstRowAsHeader ? firstRow + 1 : firstRow;
            int dataRows = Math.Max(0, lastRow - dataStart + 1);
            int columnCount = lastColumn - firstColumn + 1;

            if (columnCount > limits.MaxColumns)
                throw new InvalidDataException(
                    $"Worksheet '{worksheet.Name}' exceeds the configured maximum of {limits.MaxColumns} columns.");

            if (dataRows > limits.MaxRows)
                throw new InvalidDataException(
                    $"Worksheet '{worksheet.Name}' exceeds the configured maximum of {limits.MaxRows} data rows.");

            long cellCount = (long)dataRows * columnCount;
            if (limits.MaxCells > 0 && cellCount > limits.MaxCells)
                throw new InvalidDataException(
                    $"Worksheet '{worksheet.Name}' exceeds the configured maximum of {limits.MaxCells} cells.");

            int headerRow = firstRow;
            var usedColumnNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int column = firstColumn; column <= lastColumn; column++)
            {
                string name = firstRowAsHeader
                    ? worksheet.Cell(headerRow, column).GetFormattedString().Trim()
                    : ExcelWorksheetHelper.GetColumnLetter(column);

                if (string.IsNullOrWhiteSpace(name))
                    name = $"Column{column}";

                string uniqueName = name;
                int suffix = 1;
                while (!usedColumnNames.Add(uniqueName))
                    uniqueName = $"{name}_{++suffix}";

                table.Columns.Add(uniqueName, typeof(object));
            }

            for (int row = dataStart; row <= lastRow; row++)
            {
                if (worksheet.Row(row).IsEmpty())
                    continue;

                DataRow dataRow = table.NewRow();
                for (int column = firstColumn; column <= lastColumn; column++)
                {
                    object? value = ReadDataTableValue(worksheet.Cell(row, column));
                    dataRow[column - firstColumn] = value ?? DBNull.Value;
                }
                table.Rows.Add(dataRow);
            }

            return table;
        }

        private static object? ReadDataTableValue(IXLCell cell)
        {
            XLCellValue value = cell.HasFormula ? cell.CachedValue : cell.Value;
            return value.Type switch
            {
                XLDataType.Blank => null,
                XLDataType.Boolean => value.GetBoolean(),
                XLDataType.Number => value.GetNumber(),
                XLDataType.DateTime => value.GetDateTime(),
                XLDataType.TimeSpan => value.GetTimeSpan(),
                XLDataType.Text => value.GetText(),
                XLDataType.Error => value.GetError().ToString(),
                _ => value.ToString()
            };
        }

        private static void WriteModelsWorksheet<T>(
            XLWorkbook workbook,
            IEnumerable<T> source,
            ExcelExportOptions options,
            string? requestedName,
            int worksheetIndex)
        {
            int maximumRows = Math.Min(
                options.MaxRowsPerWorksheet ?? options.Performance.ResourceLimits.MaxRows,
                options.Performance.ResourceLimits.MaxRows);

            // Excel worksheets have 1,048,576 physical rows, including an optional header.
            maximumRows = Math.Min(
                maximumRows,
                1_048_576 - (options.IncludeHeader ? 1 : 0));
            if (maximumRows < 1)
                throw new ArgumentOutOfRangeException(nameof(options.MaxRowsPerWorksheet));

            var properties = GetExportProperties(typeof(T));
            if (properties.Length == 0)
                throw new InvalidOperationException(
                    $"No exportable columns were found on {typeof(T).Name}.");

            if (properties.Length > options.Performance.ResourceLimits.MaxColumns)
                throw new InvalidDataException("Export model exceeds the configured maximum column count.");

            string name = ExcelWorksheetHelper.CreateUniqueName(
                requestedName, new HashSet<string>(StringComparer.OrdinalIgnoreCase), worksheetIndex);
            IXLWorksheet worksheet = workbook.Worksheets.Add(name);

            int row = 1;
            if (options.IncludeHeader)
            {
                for (int column = 0; column < properties.Length; column++)
                {
                    ExcelColumnAttribute? attribute = properties[column].GetCustomAttribute<ExcelColumnAttribute>(true);
                    worksheet.Cell(row, column + 1).Value = attribute?.Name ?? properties[column].Name;
                }
                row++;
            }

            int exportedRows = 0;
            foreach (T item in source)
            {
                if (exportedRows >= maximumRows)
                    throw new InvalidDataException(
                        $"Export data exceeds the configured maximum of {maximumRows} rows.");

                long maxCells = options.Performance.ResourceLimits.MaxCells;
                long totalRowsForCells = (long)exportedRows + 1 + (options.IncludeHeader ? 1 : 0);
                if (maxCells > 0 &&
                    totalRowsForCells * Math.Max(1, properties.Length) > maxCells)
                    throw new InvalidDataException("Export exceeds the configured maximum cell count.");

                for (int column = 0; column < properties.Length; column++)
                {
                    object? value = item == null ? null : properties[column].GetValue(item);
                    IXLCell cell = worksheet.Cell(row, column + 1);

                    ExcelCellWriter.Write(
                        cell, value, options.Culture, options.DateFormat, options.TimeFormat);

                    ExcelFormatAttribute? format =
                        properties[column].GetCustomAttribute<ExcelFormatAttribute>(true);
                    if (format != null)
                        cell.Style.NumberFormat.Format = format.Format;
                }

                exportedRows++;
                row++;
            }

            int lastRow = Math.Max(1, row - 1);
            ExcelWorksheetHelper.ApplyExportLayout(
                worksheet, lastRow, Math.Max(1, properties.Length), options);
        }

        private static PropertyInfo[] GetExportProperties(Type modelType)
        {
            return modelType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && p.GetMethod?.IsPublic == true &&
                            p.GetIndexParameters().Length == 0 &&
                            p.GetCustomAttribute<ExcelIgnoreAttribute>(true) == null)
                .OrderBy(p => p.GetCustomAttribute<ExcelColumnAttribute>(true)?.Order ?? int.MaxValue)
                .ThenBy(p => p.MetadataToken)
                .ToArray();
        }

        private static void ValidateBatchOptions(ExcelBatchOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));
            if (options.BatchSize < 1)
                throw new ArgumentOutOfRangeException(nameof(options.BatchSize));
            if (options.MaxRetainedErrors < 0 ||
                options.MaxRetainedBatchErrors < 0 ||
                options.ProgressIntervalRows < 0)
                throw new ArgumentOutOfRangeException(nameof(options),
                    "Batch retention limits and progress interval cannot be negative.");
        }

        private static void ValidateImportOptions(ExcelImportOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            if (options.StartColumn < 1 || options.StartColumn > 16_384)
                throw new ArgumentOutOfRangeException(nameof(options.StartColumn));

            if (options.EndColumn.HasValue &&
                (options.EndColumn.Value < options.StartColumn || options.EndColumn.Value > 16_384))
                throw new ArgumentOutOfRangeException(nameof(options.EndColumn));

            if (options.HeaderRow < 1 || options.HeaderRow > 1_048_576)
                throw new ArgumentOutOfRangeException(nameof(options.HeaderRow));

            if (options.DataStartRow.HasValue &&
                (options.DataStartRow.Value < 1 || options.DataStartRow.Value > 1_048_576))
                throw new ArgumentOutOfRangeException(nameof(options.DataStartRow));

            if (options.WorksheetIndex.HasValue && options.WorksheetIndex.Value < 0)
                throw new ArgumentOutOfRangeException(nameof(options.WorksheetIndex));

            if (options.MaxRows.HasValue && options.MaxRows.Value < 1)
                throw new ArgumentOutOfRangeException(nameof(options.MaxRows));

            if (options.Culture == null)
                throw new ArgumentException("Culture cannot be null.", nameof(options));

            if (options.Columns == null || options.DuplicateDetection == null ||
                options.DuplicateDetection.KeyProperties == null ||
                options.Performance == null || options.Performance.ResourceLimits == null)
                throw new ArgumentException(
                    "Columns, DuplicateDetection, Performance, and ResourceLimits cannot be null.",
                    nameof(options));

            if (options.Columns.Any(mapping =>
                mapping == null ||
                string.IsNullOrWhiteSpace(mapping.SourceColumn) ||
                string.IsNullOrWhiteSpace(mapping.TargetProperty) ||
                mapping.Aliases == null))
                throw new ArgumentException(
                    "Column mappings must have source names, target properties, and non-null aliases.",
                    nameof(options));

            ValidateResourceLimits(options.Performance.ResourceLimits);

            if (options.Performance.ImportBatchSize < 1)
                throw new ArgumentOutOfRangeException(nameof(options.Performance.ImportBatchSize));
        }

        private static void ValidateExportOptions(ExcelExportOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            if (options.Performance == null || options.Performance.ResourceLimits == null)
                throw new ArgumentException("Performance and ResourceLimits cannot be null.", nameof(options));

            if (options.Culture == null || options.Style == null ||
                options.ColumnStyles == null || options.ConditionalFormats == null ||
                options.CellProtection == null)
                throw new ArgumentException(
                    "Culture, Style, ColumnStyles, ConditionalFormats, and CellProtection cannot be null.",
                    nameof(options));

            ValidateResourceLimits(options.Performance.ResourceLimits);

            if (options.MaxRowsPerWorksheet.HasValue && options.MaxRowsPerWorksheet.Value < 1)
                throw new ArgumentOutOfRangeException(nameof(options.MaxRowsPerWorksheet));
        }

        private static void ValidateResourceLimits(ExcelResourceLimits limits)
        {
            if (limits == null)
                throw new ArgumentNullException(nameof(limits));

            if (limits.MaxFileSizeBytes.HasValue && limits.MaxFileSizeBytes.Value < 0)
                throw new ArgumentOutOfRangeException(nameof(limits.MaxFileSizeBytes));

            if (limits.MaxRows < 1 || limits.MaxRows > 1_048_576 ||
                limits.MaxColumns < 1 || limits.MaxColumns > 16_384 ||
                limits.MaxWorksheets < 1)
                throw new ArgumentOutOfRangeException(nameof(limits),
                    "MaxRows must be 1..1,048,576, MaxColumns must be 1..16,384, and MaxWorksheets must be greater than zero.");

            if (limits.MaxCells < 0 ||
                limits.MaxRetainedErrors < 0 ||
                limits.MaxRetainedWarnings < 0 ||
                limits.MaxRetainedBatchErrors < 0)
                throw new ArgumentOutOfRangeException(nameof(limits),
                    "MaxCells and diagnostic retention limits cannot be negative.");
        }

        private static XLWorkbook OpenWorkbook(
            Stream source,
            ExcelResourceLimits limits)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (source.CanSeek)
            {
                if (limits.MaxFileSizeBytes.HasValue &&
                    source.Length > limits.MaxFileSizeBytes.Value)
                    throw new InvalidDataException(
                        "Excel stream exceeds the configured maximum file size.");

                source.Position = 0;
                return ExcelWorkbookFactory.Open(source);
            }

            using MemoryStream buffered = CreateBoundedInputCopy(source, limits);
            return ExcelWorkbookFactory.Open(buffered);
        }

        private static MemoryStream CreateBoundedInputCopy(
            Stream source,
            ExcelResourceLimits limits)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            if (!source.CanRead)
                throw new ArgumentException("The input stream must be readable.", nameof(source));

            if (source.CanSeek)
                source.Position = 0;

            var buffered = new MemoryStream();
            byte[] buffer = new byte[81920];
            long totalBytes = 0;
            long? maximumBytes = limits.MaxFileSizeBytes;

            try
            {
                int read;
                while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                {
                    totalBytes += read;
                    if (maximumBytes.HasValue && totalBytes > maximumBytes.Value)
                        throw new InvalidDataException(
                            "Excel stream exceeds the configured maximum file size.");

                    buffered.Write(buffer, 0, read);
                }

                buffered.Position = 0;
                return buffered;
            }
            catch
            {
                buffered.Dispose();
                throw;
            }
        }

        private static int CountExportableTables(DataSet dataSet, ExcelExportOptions options)
        {
            int count = dataSet.Tables.Cast<DataTable>().Count(table =>
                table.Columns.Count > 0 &&
                (options.IncludeEmptyTables || table.Rows.Count > 0));

            return count == 0 ? 1 : count;
        }

        private static int CountExportableRows(DataSet dataSet, ExcelExportOptions options)
        {
            return dataSet.Tables.Cast<DataTable>()
                .Where(table => table.Columns.Count > 0 &&
                    (options.IncludeEmptyTables || table.Rows.Count > 0))
                .Sum(table => table.Rows.Count);
        }

        private static void ValidateWorksheetCount(XLWorkbook workbook, ExcelResourceLimits limits)
        {
            if (workbook.Worksheets.Count > limits.MaxWorksheets)
                throw new InvalidDataException("Workbook exceeds the configured maximum worksheet count.");
        }

        private static void SaveWorkbook(
            Func<MemoryStream> createStream,
            string filePath,
            bool overwrite)
        {
            string path = ExcelWorkbookFactory.NormalizeOutputPath(filePath);
            if (!overwrite && File.Exists(path))
                throw new IOException($"Output file already exists: {path}");

            string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            using MemoryStream stream = createStream();
            SaveStream(stream, path, overwrite);
        }

        private static void SaveStream(MemoryStream stream, string filePath, bool overwrite)
        {
            string path = ExcelWorkbookFactory.NormalizeOutputPath(filePath);
            if (!overwrite && File.Exists(path))
                throw new IOException($"Output file already exists: {path}");

            string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            using var file = new FileStream(
                path,
                overwrite ? FileMode.Create : FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);

            if (stream.CanSeek)
                stream.Position = 0;

            stream.CopyTo(file);
        }
    }
}
