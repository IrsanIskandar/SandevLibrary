# SandevLibrary Excel

Dynamic XLSX import/export library built on ClosedXML.

## Main API

Use `ExcelWorkbookService` for typed import/export, DataTable/DataSet export, and batched imports.
Use model attributes for column names, aliases, required fields, order, and formatting.

## Quick start

```csharp
var result = ExcelWorkbookService.Import<InventoryImportModel>(
    stream,
    new ExcelImportOptions
    {
        WorksheetName = "Inventory",
        HasHeader = true
    });
```

```csharp
byte[] file = ExcelWorkbookService.ExportToBytes(
    rows,
    new ExcelExportOptions
    {
        WorksheetName = "Inventory",
        FreezeHeader = true
    });
```

## Documentation

- [Public API Guide](Documentation/PUBLIC-API.md)

## API design

The public surface focuses on the workbook facade, options, results, attributes, validation
contracts, template generation, and DataTable/DataSet convenience extensions. Mapping and
validation implementation engines are internal to reduce IntelliSense noise.
