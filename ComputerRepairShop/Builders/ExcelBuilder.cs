using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;

namespace ComputerRepairShop.Builders
{
    public class ExcelBuilder : IDocumentBuilder
    {
        private SheetData _sheetData = new SheetData();
        private uint _currentRowIndex = 1;

        public void AddTitle(string title)
        {
            var row = new Row { RowIndex = _currentRowIndex++ };
            row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(title) });
            _sheetData.Append(row);
        }

        public void AddText(string text)
        {
            var row = new Row { RowIndex = _currentRowIndex++ };
            row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(text) });
            _sheetData.Append(row);
        }

        public void AddTable<T>(IEnumerable<T> data, string[] headers, Func<T, object[]> rowSelector)
        {
            var headerRow = new Row { RowIndex = _currentRowIndex++ };
            foreach (var header in headers)
            {
                headerRow.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(header) });
            }
            _sheetData.Append(headerRow);

            foreach (var item in data)
            {
                var row = new Row { RowIndex = _currentRowIndex++ };
                var values = rowSelector(item);
                foreach (var val in values)
                {
                    row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(val?.ToString() ?? "") });
                }
                _sheetData.Append(row);
            }
        }

        public void AddTotalRow(string totalLabel, IEnumerable<decimal> sums)
        {
            var row = new Row { RowIndex = _currentRowIndex++ };
            row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(totalLabel) });
            foreach (var sum in sums)
            {
                row.Append(new Cell { DataType = CellValues.Number, CellValue = new CellValue(sum.ToString()) });
            }
            _sheetData.Append(row);
        }

        public void Save(string filePath)
        {
            using (var spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                var workbookPart = spreadsheetDocument.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();
                var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(_sheetData);
                var sheets = workbookPart.Workbook.AppendChild(new Sheets());
                var sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
                sheets.Append(sheet);
                workbookPart.Workbook.Save();
            }
        }
    }
}