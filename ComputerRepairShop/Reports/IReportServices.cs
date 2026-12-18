using System;
using System.Collections.Generic;

namespace ComputerRepairShop.Reports
{
    public interface IWordReportService { void GenerateReport(string filePath, List<string> selectedEntities); }
    public interface IExcelReportService { void GenerateReport(string filePath, DateTime startDate, DateTime endDate); }
    public interface IPdfReportService { void GenerateReport(string filePath, DateTime targetDate); }
}