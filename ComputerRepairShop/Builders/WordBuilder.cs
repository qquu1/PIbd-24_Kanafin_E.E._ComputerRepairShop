using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerRepairShop.Builders
{
    public class WordBuilder : IDocumentBuilder
    {
        private readonly Body _body = new Body();

        public void AddTitle(string title)
        {
            var run = new Run(new Text(title) { Space = SpaceProcessingModeValues.Preserve });
            run.RunProperties = new RunProperties(new Bold());
            _body.Append(new Paragraph(run));
        }

        public void AddText(string text)
        {
            _body.Append(new Paragraph(
                new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve })));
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

            var table = new Table();

            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 })));

            var widths = columnWidths != null && columnWidths.Length == headers.Length
                ? columnWidths
                : Enumerable.Repeat(150, headers.Length).ToArray();

            var tableGrid = new TableGrid();
            foreach (var w in widths)
                tableGrid.Append(new GridColumn { Width = (w * 15).ToString() });
            table.AppendChild(tableGrid);

            var headerRow = new TableRow();
            foreach (var h in headers)
            {
                var run = new Run(new Text(h));
                run.RunProperties = new RunProperties(new Bold());
                headerRow.Append(new TableCell(new Paragraph(run)));
            }
            table.AppendChild(headerRow);

            foreach (var item in items)
            {
                var row = new TableRow();
                var values = rowSelector(item);
                foreach (var val in values)
                {
                    row.Append(new TableCell(new Paragraph(
                        new Run(new Text(val?.ToString() ?? string.Empty)))));
                }
                table.AppendChild(row);
            }

            _body.Append(table);
        }

        public void Save(string filePath)
        {
            using var wordDocument = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document(_body);
            mainPart.Document.Save();
        }
    }
}