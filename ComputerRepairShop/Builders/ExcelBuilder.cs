using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SpreadsheetFont = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace ComputerRepairShop.Builders
{
    public class ExcelBuilder : IDocumentBuilder
    {
        private readonly SheetData _sheetData = new SheetData();
        private uint _currentRowIndex = 1;

        private readonly Dictionary<int, int> _columnMaxLengths = new Dictionary<int, int>();

        private const uint StyleNormal = 0;
        private const uint StyleBold = 1;
        private const uint StyleBorder = 2;
        private const uint StyleBoldBorder = 3;

        public void AddTitle(string title)
        {
            var row = new Row { RowIndex = _currentRowIndex++ };
            row.Append(new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(title),
                StyleIndex = StyleBold
            });
            _sheetData.Append(row);

            TrackWidth(0, title);
        }

        public void AddText(string text)
        {
            var row = new Row { RowIndex = _currentRowIndex++ };
            row.Append(new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text),
                StyleIndex = StyleNormal
            });
            _sheetData.Append(row);

            TrackWidth(0, text);
        }

        public void AddTable<T>(
            IEnumerable<T> data,
            string[] headers,
            Func<T, object[]> rowSelector,
            int[] columnWidths = null)
        {
            if (headers == null || headers.Length == 0)
                throw new ArgumentException("Заголовки таблицы не заданы.", nameof(headers));

            var items = data?.ToList() ?? new List<T>();

            foreach (var item in items)
            {
                var values = rowSelector(item);
                if (values == null || values.Length != headers.Length)
                    throw new InvalidOperationException(
                        $"Количество значений в строке ({values?.Length ?? 0}) не совпадает с количеством заголовков ({headers.Length}).");
            }

            
            var headerRow = new Row { RowIndex = _currentRowIndex++ };
            for (int i = 0; i < headers.Length; i++)
            {
                headerRow.Append(new Cell
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(headers[i]),
                    StyleIndex = StyleBoldBorder
                });
                TrackWidth(i, headers[i]);
            }
            _sheetData.Append(headerRow);

       
            foreach (var item in items)
            {
                var row = new Row { RowIndex = _currentRowIndex++ };
                var values = rowSelector(item);
                for (int i = 0; i < values.Length; i++)
                {
                    var text = values[i]?.ToString() ?? string.Empty;
                    row.Append(new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(text),
                        StyleIndex = StyleBorder
                    });
                    TrackWidth(i, text);
                }
                _sheetData.Append(row);
            }
        }

        public void AddTotalRow(string totalLabel, IEnumerable<decimal> sums)
        {
            var row = new Row { RowIndex = _currentRowIndex++ };

            row.Append(new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(totalLabel),
                StyleIndex = StyleBoldBorder
            });
            TrackWidth(0, totalLabel);

            int col = 1;
            foreach (var sum in sums ?? Enumerable.Empty<decimal>())
            {
                var text = sum.ToString(CultureInfo.InvariantCulture);
                row.Append(new Cell
                {
                    DataType = CellValues.Number,
                    CellValue = new CellValue(text),
                    StyleIndex = StyleBoldBorder
                });
                TrackWidth(col, text);
                col++;
            }

            _sheetData.Append(row);
        }

        public void Save(string filePath)
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);

            var workbookPart = spreadsheetDocument.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var worksheet = new Worksheet();

         
            worksheet.Append(BuildColumns());

            worksheet.Append(_sheetData);
            worksheetPart.Worksheet = worksheet;

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });

            workbookPart.Workbook.Save();
        }

        private void TrackWidth(int columnIndex, string text)
        {
            var len = text?.Length ?? 0;
            if (!_columnMaxLengths.TryGetValue(columnIndex, out var current) || len > current)
                _columnMaxLengths[columnIndex] = len;
        }

 
        private Columns BuildColumns()
        {
            var columns = new Columns();

            if (_columnMaxLengths.Count == 0)
                return columns;

            var maxColumn = _columnMaxLengths.Keys.Max();

            for (int i = 0; i <= maxColumn; i++)
            {
                var len = _columnMaxLengths.TryGetValue(i, out var l) ? l : 0;

      
                var width = Math.Min(Math.Max(len + 2, 8), 60);

                columns.Append(new Column
                {
                    Min = (uint)(i + 1),
                    Max = (uint)(i + 1),
                    Width = width,
                    CustomWidth = true,
                    BestFit = true
                });
            }

            return columns;
        }

        private static Stylesheet CreateStylesheet()
        {
            return new Stylesheet(
                new Fonts(
                    new SpreadsheetFont(),
                    new SpreadsheetFont(new Bold())
                ),
                new Fills(
                    new Fill(new PatternFill { PatternType = PatternValues.None }),
                    new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
                ),
                new Borders(
                    new Border(),
                    new Border(
                        new LeftBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new RightBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new TopBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new BottomBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new DiagonalBorder())
                ),
                new CellStyleFormats(
                    new CellFormat { NumberFormatId = 0, FontId = 0, FillId = 0, BorderId = 0 }
                ),
                new CellFormats(
                    new CellFormat { NumberFormatId = 0, FontId = 0, FillId = 0, BorderId = 0 },
                    new CellFormat { NumberFormatId = 0, FontId = 1, FillId = 0, BorderId = 0, ApplyFont = true },
                    new CellFormat { NumberFormatId = 0, FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true },
                    new CellFormat { NumberFormatId = 0, FontId = 1, FillId = 0, BorderId = 1, ApplyFont = true, ApplyBorder = true }
                ),
                new CellStyles(
                    new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }
                )
            );
        }
    }
}