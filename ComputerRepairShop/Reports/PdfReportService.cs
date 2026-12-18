using ComputerRepairShop.Builders;
using ComputerRepairShop.Data;
using ComputerRepairShop.Extensions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerRepairShop.Reports
{
    public class PdfReportService : IPdfReportService
    {
        private readonly DataContext _context;
        private readonly ILogger<PdfReportService> _logger;

        public PdfReportService(DataContext context, ILogger<PdfReportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void GenerateReport(string filePath, DateTime targetDate)
        {
            _logger.LogInformation(
                "Формирование PDF отчета. Дата: {Date:dd.MM.yyyy}, Путь: {Path}",
                targetDate, filePath);

            try
            {
                var builder = new PdfBuilder();
                builder.AddTitle($"Распределение запчастей на {targetDate:dd.MM.yyyy}");


                var rawData = _context.OrderSpareParts
                    .Where(osp => osp.RepairOrder.OrderDate.Date == targetDate.Date)
                    .GroupBy(osp => osp.SparePart.PartCategory)
                    .Select(g => new { Category = g.Key, TotalCount = g.Sum(x => x.Count) })
                    .ToList();


                var chartData = rawData.ToDictionary(
                    item => item.Category.GetDescription(),
                    item => (double)item.TotalCount);

                if (!chartData.Any())
                {
                    builder.AddText("Нет данных за выбранную дату.");
                    builder.Save(filePath);

                    _logger.LogInformation(
                        "PDF отчет сформирован (нет данных). Дата: {Date:dd.MM.yyyy}, Путь: {Path}",
                        targetDate, filePath);
                    return;
                }

                builder.AddPieChart("Запчасти по категориям", chartData);
                builder.Save(filePath);

                _logger.LogInformation(
                    "PDF отчет успешно сформирован: {Path}. Дата: {Date:dd.MM.yyyy}, Категорий: {Count}",
                    filePath, targetDate, chartData.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка формирования PDF отчета. Дата: {Date:dd.MM.yyyy}, Путь: {Path}",
                    targetDate, filePath);
                throw;
            }
        }
    }
}