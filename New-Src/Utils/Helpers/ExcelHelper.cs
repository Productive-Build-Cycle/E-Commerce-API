using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using System.Reflection;
using Utils.Attributes;

namespace Utils.Helpers;

public static class ExcelHelper
{
    extension(IFormFile file)
    {
        public List<string> GetHeaders(int sheetIndex = 1)
        {
            using var stream = file.OpenReadStream();
            return GetHeaders(stream, sheetIndex);
        }

        public List<T> ImportFromExcel<T>(Func<IXLRow, Dictionary<string, int>, T> mapFunc, int sheetIndex = 1)
        {
            using var stream = file.OpenReadStream();
            return stream.ImportFromExcel(mapFunc, sheetIndex);
        }
        public bool HasUniqueHeaders(int sheetIndex = 1)
        {
            using var stream = file.OpenReadStream();
            return stream.HasUniqueHeaders(sheetIndex);
        }
    }

    extension(Stream excelStream)
    {
        public List<string> GetHeaders(int sheetIndex = 1)
        {
            using var workbook = new XLWorkbook(excelStream);
            var worksheet = workbook.Worksheet(sheetIndex);
            var firstRow = worksheet.FirstRowUsed();

            var headers = new List<string>();
            if (firstRow == null) return headers;

            foreach (var cell in firstRow.CellsUsed())
            {
                var headerValue = cell.GetValue<string>()?.Trim();
                if (!string.IsNullOrEmpty(headerValue))
                {
                    headers.Add(headerValue);
                }
            }
            return headers;
        }

        public List<T> ImportFromExcel<T>(Func<IXLRow, Dictionary<string, int>, T> mapFunc, int sheetIndex = 1)
        {
            using var workbook = new XLWorkbook(excelStream);
            var worksheet = workbook.Worksheet(sheetIndex);

            var headerIndices = BuildHeaderIndexMap(worksheet);
            var dataRows = worksheet.RowsUsed().Skip(1);
            var result = new List<T>();

            foreach (var row in dataRows)
            {
                var mappedItem = mapFunc(row, headerIndices);
                if (mappedItem != null)
                {
                    result.Add(mappedItem);
                }
            }

            return result;
        }
        public bool HasUniqueHeaders(int sheetIndex = 1)
        {
            using var workbook = new XLWorkbook(excelStream);
            var worksheet = workbook.Worksheet(sheetIndex);
            var firstRow = worksheet.FirstRowUsed();

            if (firstRow == null) return true;

            // استفاده از HashSet با حساسیت نسبت به کوچک و بزرگ نبودن حروف (Case-Insensitive)
            var seenHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var cell in firstRow.CellsUsed())
            {
                var headerValue = cell.GetValue<string>()?.Trim();

                if (!string.IsNullOrEmpty(headerValue))
                {
                    // اگر HashSet نتواند اضافه کند یعنی این هدر از قبل وجود داشته (تکراری است)
                    if (!seenHeaders.Add(headerValue))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    extension<T>(IEnumerable<T> data)
    {
        public byte[] ExportToExcel()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Report");

            var properties = GetOrderedProperties<T>();

            // نوشتن هدرها
            for (int i = 0; i < properties.Count; i++)
            {
                worksheet.Cell(1, i + 1).Value = properties[i].Title;
            }

            // نوشتن داده‌ها
            int rowIndex = 2;
            foreach (var item in data)
            {
                for (int colIndex = 0; colIndex < properties.Count; colIndex++)
                {
                    var val = properties[colIndex].Property.GetValue(item);
                    worksheet.Cell(rowIndex, colIndex + 1).Value = val != null ? XLCellValue.FromObject(val) : string.Empty;
                }
                rowIndex++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }

    private static List<(PropertyInfo Property, string Title, int Order)> GetOrderedProperties<T>()
    {
        return [.. typeof(T).GetProperties()
            .Select(p => new
            {
                Property = p,
                Attribute = p.GetCustomAttribute<ExcelColumnAttribute>()
            })
            .Where(x => x.Attribute != null)
            .Select(x => (
                x.Property,
                x.Attribute!.Title,
                x.Attribute.Order
            ))
            .OrderBy(x => x.Order)];
    }

    private static Dictionary<string, int> BuildHeaderIndexMap(IXLWorksheet worksheet)
    {
        var headerRow = worksheet.FirstRowUsed();
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        if (headerRow == null) return map;

        foreach (var cell in headerRow.CellsUsed())
        {
            var headerName = cell.GetValue<string>()?.Trim();
            if (!string.IsNullOrEmpty(headerName) && !map.ContainsKey(headerName))
            {
                map[headerName] = cell.Address.ColumnNumber;
            }
        }

        return map;
    }
}
