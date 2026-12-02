using ComputerRepairShop.Builders; 
using ComputerRepairShop.Data;
using ComputerRepairShop.Entities.Enums;
using ComputerRepairShop.Extensions; 
using Microsoft.EntityFrameworkCore;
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
            try
            {
                var builder = new PdfBuilder();
                builder.AddTitle($"Распределение запчастей на {targetDate:dd.MM.yyyy}");

                var rawData = _context.OrderSpareParts
                    .Include(osp => osp.RepairOrder)
                    .Include(osp => osp.SparePart)
                    .Where(osp => osp.RepairOrder.OrderDate.Date == targetDate.Date)
                    .GroupBy(osp => osp.SparePart.PartCategory)
                    .Select(g => new { Category = g.Key, TotalCount = g.Sum(x => x.Count) })
                    .ToList();

                var chartData = new Dictionary<string, double>();
                foreach (var item in rawData)
                {
                    string categoryName = item.Category.GetDescription();
                    chartData[categoryName] = item.TotalCount;
                }

                if (!chartData.Any())
                {
                    builder.AddText("Нет данных за выбранную дату.");
                    builder.Save(filePath);
                    return;
                }

                builder.AddPieChart("Запчасти по категориям", chartData);
                builder.Save(filePath);
                _logger.LogInformation("PDF отчет сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка PDF отчета");
                throw;
            }
        }
    }
}