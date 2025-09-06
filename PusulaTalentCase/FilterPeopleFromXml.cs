using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

public static class FilterPeopleFromXmlSolver
{
    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return JsonSerializer.Serialize(new
            {
                Names = Array.Empty<string>(),
                TotalSalary = 0m,
                AverageSalary = 0m,
                MaxSalary = 0m,
                Count = 0
            });

        var doc = XDocument.Parse(xmlData);

        DateTime cutoff = new DateTime(2019, 1, 1); // “2019’dan önce”
        var people = doc.Root?
                      .Elements("Person")
                      .Select(p => new
                      {
                          Name = (string?)p.Element("Name") ?? "",
                          Age = (int?)p.Element("Age") ?? 0,
                          Department = (string?)p.Element("Department") ?? "",
                          Salary = decimal.TryParse(((string?)p.Element("Salary")) ?? "0",
                                                    NumberStyles.Any,
                                                    CultureInfo.InvariantCulture,
                                                    out var s) ? s : 0m,
                          HireDate = DateTime.TryParse((string?)p.Element("HireDate"),
                                                       CultureInfo.InvariantCulture,
                                                       DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                                                       out var d) ? d : DateTime.MinValue
                      })
                      .Where(x =>
                          x.Age > 30 &&
                          string.Equals(x.Department, "IT", StringComparison.OrdinalIgnoreCase) &&
                          x.Salary > 5000m &&
                          x.HireDate < cutoff)
                      .ToList() ?? new();

        var names = people.Select(x => x.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        decimal total = people.Sum(x => x.Salary);
        decimal avg = people.Count > 0 ? Math.Round(people.Average(x => x.Salary), 2) : 0m;
        decimal max = people.Count > 0 ? people.Max(x => x.Salary) : 0m;

        var result = new
        {
            Names = names,
            TotalSalary = total,
            AverageSalary = avg,
            MaxSalary = max,
            Count = people.Count
        };

        return JsonSerializer.Serialize(result);
    }
}
