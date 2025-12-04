using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;
using MyAutomationFramework.Models;

namespace MyAutomationFramework.Utils
{
    public static class ExcelReader
    {
        public static List<WeatherResponse> Read(string excelPath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var list = new List<WeatherResponse>();
            using var package = new ExcelPackage(new FileInfo(excelPath));
            var sheet = package.Workbook.Worksheets[0];

            int row = 2;
            while (sheet.Cells[row, 1].Value != null)
            {
                list.Add(new WeatherResponse
                {
                    City = sheet.Cells[row, 1].Text,
                    Temperature = int.Parse(sheet.Cells[row, 2].Text)
                });
                row++;
            }

            return list;
        }
    }
}
