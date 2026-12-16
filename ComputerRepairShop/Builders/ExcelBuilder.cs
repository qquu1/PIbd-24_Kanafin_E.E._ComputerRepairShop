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
            foreach (var header in headers)
            {
                headerRow.Append(new Cell
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(header),
                    StyleIndex = StyleBoldBorder
                });
            }
            _sheetData.Append(headerRow);

  
            foreach (var item in items)
            {
                var row = new Row { RowIndex = _currentRowIndex++ };
                var values = rowSelector(item);
                foreach (var val in values)
                {
                    row.Append(new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(val?.ToString() ?? string.Empty),
                        StyleIndex = StyleBorder
                    });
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

            foreach (var sum in sums ?? Enumerable.Empty<decimal>())
            {
                row.Append(new Cell
                {
                    DataType = CellValues.Number,
                    CellValue = new CellValue(sum.ToString(CultureInfo.InvariantCulture)),
                    StyleIndex = StyleBoldBorder
                });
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
            worksheetPart.Worksheet = new Worksheet(_sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });

            workbookPart.Workbook.Save();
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