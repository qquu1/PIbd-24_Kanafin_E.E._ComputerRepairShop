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
        private Document _document;
        private Section _section;

        public PdfBuilder()
        {
            // 1. Активируем лицензию
            PdfSharpLicense.SetAgplLicense();

            // 2. Назначаем наш загрузчик шрифтов Windows
            if (GlobalFontSettings.FontResolver == null)
            {
                GlobalFontSettings.FontResolver = new WindowsFontResolver();
            }

            _document = new Document();
            _section = _document.AddSection();

            // Настройка шрифта для кириллицы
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
            // Добавляем заголовок текстом перед диаграммой
            var titleParagraph = _section.AddParagraph(chartTitle);
            titleParagraph.Format.Font.Bold = true;
            titleParagraph.Format.SpaceAfter = 10;

            // Создаем диаграмму
            var chart = new Chart();
            chart.Width = 450;
            chart.Height = 350;

            // Задаем тип диаграммы
            chart.Type = ChartType.Pie2D;

            // Добавляем серию данных и серию подписей (категорий)
            var series = chart.SeriesCollection.AddSeries();
            var xSeries = chart.XValues.AddXSeries();

            foreach (var kvp in data)
            {
                // Добавляем числовое значение
                series.Add(kvp.Value);

                // Добавляем текстовую метку (название категории)
                xSeries.Add(kvp.Key);
            }

            // Включаем подписи значений на секторах и легенду справа
            series.HasDataLabel = true;
            chart.RightArea.AddLegend();

            // Добавляем диаграмму в секцию документа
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
