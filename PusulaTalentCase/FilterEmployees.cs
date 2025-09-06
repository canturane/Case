using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

public static class FilterEmployeesSolver
{
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        if (employees == null)
        {
            return JsonSerializer.Serialize(new
            {
                Names = Array.Empty<string>(),
                TotalSalary = 0m,
                AverageSalary = 0m,
                MinSalary = 0m,
                MaxSalary = 0m,
                Count = 0
            });
        }

        // “İşe giriş tarihi 2017’den sonra” — örnek 5 (2017-12-31) dahil edilmiş.
        // Bu yüzden >= 2017-01-01 yorumunu uyguluyoruz (2017 yılı ve sonrası).
        var hireCutoffInclusive = new DateTime(2017, 1, 1);

        var filtered = employees
            .Where(e =>
                e.Age >= 25 && e.Age <= 40 &&
                (string.Equals(e.Department, "IT", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(e.Department, "Finance", StringComparison.OrdinalIgnoreCase)) &&
                e.Salary >= 5000m && e.Salary <= 9000m &&
                e.HireDate >= hireCutoffInclusive)
            .ToList();

        var orderedNames = filtered
            .Select(e => e.Name ?? string.Empty)
            .OrderByDescending(n => n.Length)
            .ThenBy(n => n, StringComparer.Ordinal)
            .ToArray();

        decimal total = filtered.Sum(e => e.Salary);
        decimal avg = filtered.Count > 0 ? Math.Round(filtered.Average(e => e.Salary), 2) : 0m;
        decimal min = filtered.Count > 0 ? filtered.Min(e => e.Salary) : 0m;
        decimal max = filtered.Count > 0 ? filtered.Max(e => e.Salary) : 0m;

        var result = new
        {
            Names = orderedNames,
            TotalSalary = total,
            AverageSalary = avg,
            MinSalary = min,
            MaxSalary = max,
            Count = filtered.Count
        };

        return JsonSerializer.Serialize(result);
    }
}
