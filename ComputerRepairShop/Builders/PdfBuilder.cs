using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp;
using PdfSharp.Fonts;
using PdfSharp.License;
using System.Collections.Generic;

namespace ComputerRepairShop.Builders
{
    public class PdfBuilder : IDocumentBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder()
        {
            PdfSharpLicense.SetAgplLicense();

            if (GlobalFontSettings.FontResolver == null)
                GlobalFontSettings.FontResolver = new WindowsFontResolver();

            _document = new Document();
            _section = _document.AddSection();

            var style = _document.Styles["Normal"];
            style.Font.Name = "Segoe UI";
        }

        public void AddTitle(string title)
        {
            var paragraph = _section.AddParagraph(title);
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.SpaceAfter = 10;
        }

        public void AddText(string text)
        {
            _section.AddParagraph(text);
        }


        public void AddPieChart(string chartTitle, Dictionary<string, double> data)
        {
            var titleParagraph = _section.AddParagraph(chartTitle);
            titleParagraph.Format.Font.Bold = true;
            titleParagraph.Format.SpaceAfter = 10;

            var chart = new Chart { Width = 450, Height = 350, Type = ChartType.Pie2D };

            var series = chart.SeriesCollection.AddSeries();
            var xSeries = chart.XValues.AddXSeries();

            foreach (var kvp in data)
            {
                series.Add(kvp.Value);
                xSeries.Add(kvp.Key);
            }

            series.HasDataLabel = true;
            chart.RightArea.AddLegend();

            _section.Add(chart);
        }

        public void Save(string filePath)
        {
            var pdfRenderer = new PdfDocumentRenderer { Document = _document };
            pdfRenderer.RenderDocument();
            pdfRenderer.PdfDocument.Save(filePath);
        }
    }
}