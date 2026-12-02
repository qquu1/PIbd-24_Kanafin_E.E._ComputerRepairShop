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
        private Body _body = new Body();

        public void AddTitle(string title)
        {
            var paragraph = new Paragraph(new Run(new Text(title) { Space = SpaceProcessingModeValues.Preserve }));
            paragraph.Descendants<Run>().First().RunProperties = new RunProperties(new Bold());
            _body.Append(paragraph);
        }

        public void AddText(string text)
        {
            var paragraph = new Paragraph(new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
            _body.Append(paragraph);
        }

        public void AddTable<T>(IEnumerable<T> data, string[] headers, Func<T, string[]> rowSelector, int[] columnWidths)
        {
            var table = new Table();

            var tblProperties = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            );
            table.AppendChild(tblProperties);

            var tableGrid = new TableGrid();
            foreach (var width in columnWidths)
            {
                tableGrid.Append(new GridColumn { Width = (width * 15).ToString() });
            }
            table.AppendChild(tableGrid);

            var headerRow = new TableRow();
            foreach (var h in headers)
            {
                var cell = new TableCell(new Paragraph(new Run(new Text(h))));
                cell.Descendants<Run>().First().RunProperties = new RunProperties(new Bold());
                headerRow.Append(cell);
            }
            table.AppendChild(headerRow);

            foreach (var item in data)
            {
                var row = new TableRow();
                var values = rowSelector(item);
                foreach (var val in values)
                {
                    row.Append(new TableCell(new Paragraph(new Run(new Text(val ?? string.Empty)))));
                }
                table.AppendChild(row);
            }

            _body.Append(table);
        }

        public void Save(string filePath)
        {
            using (var wordDocument = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
            {
                var mainPart = wordDocument.AddMainDocumentPart();
                mainPart.Document = new Document(_body);
                mainPart.Document.Save();
            }
        }
    }
}