# SandevLibrary Excel — Public API Guide

This guide describes the intended application-facing API in this package. The main entry point
for workbook import and export is `ExcelWorkbookService`. Mapping and row-validation engines
are implementation details and are internal.

## 1. Import an XLSX file into models

```csharp
using SandevLibrary.FilesExtensions.Excel.Services;
using SandevLibrary.FilesExtensions.Excel.Options;
using SandevLibrary.FilesExtensions.Excel.Results;

using var stream = upload.OpenReadStream();

ExcelImportResult<InventoryImportModel> result =
    ExcelWorkbookService.Import<InventoryImportModel>(
        stream,
        new ExcelImportOptions
        {
            WorksheetName = "Inventory",
            HasHeader = true,
            SkipEmptyRows = true,
            EnableDataAnnotationsValidation = true
        });

if (result.HasErrors)
{
    // Inspect result.Errors and result.Warnings.
}

List<InventoryImportModel> rows = result.Data.ToList();
```

Import accepts a `Stream`, `byte[]`, or file path. `ExcelImportResult<T>` exposes `Data`,
`Rows`, row counts, truncation information, `Errors`, and `Warnings`. Row detail retention
can be enabled with `ExcelImportOptions.IncludeRowDetails`.

## 2. Map Excel columns with attributes

```csharp
using SandevLibrary.FilesExtensions.Excel.Attributes;

public sealed class InventoryImportModel
{
    [ExcelColumn("Item Code", Required = true, Aliases = new[] { "ItemCode", "Code" }, Order = 0)]
    public string ItemCode { get; set; } = string.Empty;

    [ExcelColumn("Quantity", Required = true, Order = 1)]
    public decimal Quantity { get; set; }

    [ExcelFormat("yyyy-MM-dd")]
    public DateTime? ExpireDate { get; set; }

    [ExcelIgnore]
    public int InternalRowId { get; set; }
}
```

`ExcelColumnAttribute` supports a primary header name, aliases, required flag, and export order.
Use `ExcelFormatAttribute` for a property format and `ExcelIgnoreAttribute` to exclude a
property from Excel mapping.

## 3. Add application-specific validation

Implement `IExcelRowValidator<T>` and pass the validator to an `Import` overload:

```csharp
using SandevLibrary.FilesExtensions.Excel.Validation;

public sealed class InventoryImportValidator : IExcelRowValidator<InventoryImportModel>
{
    public ExcelValidationResult Validate(InventoryImportModel item, int excelRowNumber)
    {
        var result = new ExcelValidationResult();

        if (item.Quantity <= 0)
            result.AddError("Quantity must be greater than zero.", nameof(item.Quantity), "INVALID_QTY");

        return result;
    }
}
```

The validator should validate the imported model. Database persistence and transaction handling
belong in the consuming application/service layer.

## 4. Export models

```csharp
using SandevLibrary.FilesExtensions.Excel.Services;
using SandevLibrary.FilesExtensions.Excel.Options;

byte[] content = ExcelWorkbookService.ExportToBytes(
    inventoryRows,
    new ExcelExportOptions
    {
        WorksheetName = "Inventory",
        IncludeHeader = true,
        FreezeHeader = true,
        EnableAutoFilter = true,
        AutoFitColumns = true
    });
```

The service also provides stream and file export overloads, plus `DataTable` and `DataSet`
export support. `ExcelExportResult` is available through the result-returning export method.

## 5. Generate an import template

```csharp
using SandevLibrary.FilesExtensions.Excel.Templates;

byte[] template = ExcelTemplateService.GenerateBytes<InventoryImportModel>(
    new ExcelTemplateOptions
    {
        WorksheetName = "Inventory",
        IncludeSampleRow = true,
        IncludeInstructionsWorksheet = true
    });
```

Template columns can be inferred from model attributes or configured explicitly through
`ExcelTemplateOptions.Columns`. Dropdown validation, sample rows, formatting, and an
instructions worksheet are configurable.

## 6. Large imports and batch processing

Use `ExcelWorkbookService.ImportBatchesAsync<T>` when valid records should be forwarded to a
callback in bounded batches instead of retaining every model in memory. Configure
`ExcelBatchOptions`, progress reporting, and cancellation as required.

The lower-level `ExcelBatchProcessor` remains available as an advanced utility, but most
application code should use `ImportBatchesAsync<T>`.

## 7. Recommended application-facing types

- `ExcelWorkbookService`
- `ExcelImportOptions` / `ExcelExportOptions`
- `ExcelColumnAttribute` / `ExcelFormatAttribute` / `ExcelIgnoreAttribute`
- `ExcelImportResult<T>` / `ExcelExportResult`
- `IExcelRowValidator<T>` / `ExcelValidationResult`
- `ExcelTemplateService` / `ExcelTemplateOptions`
- `DataTableExtensions` / `DataSetExtensions`

Types under `Internal` and implementation helpers under `Mapping` and `Validation` are not
intended as direct application entry points.
