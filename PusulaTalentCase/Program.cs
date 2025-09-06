using System;
using System.Collections.Generic;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("1) MaxIncreasingSubArrayAsJson");
        var arr = new List<int> { 1, 3, 5, 4, 7, 8, 2 };
        var result1 = MaxIncreasingSubArrayAsJsonSolver.MaxIncreasingSubArrayAsJson(arr);
        Console.WriteLine(result1);

        Console.WriteLine("\n2) LongestVowelSubsequenceAsJson");
        var words = new List<string> { "miscellaneous", "queue", "sky", "cooperative" };
        var result2 = LongestVowelSubsequenceAsJsonSolver.LongestVowelSubsequenceAsJson(words);
        Console.WriteLine(result2);

        Console.WriteLine("\n3) FilterPeopleFromXml");
        string xmlData = @"
        <People>
            <Person>
                <Name>Ali</Name>
                <Age>35</Age>
                <Department>IT</Department>
                <Salary>6000</Salary>
                <HireDate>2018-06-01</HireDate>
            </Person>
            <Person>
                <Name>Ayşe</Name>
                <Age>28</Age>
                <Department>HR</Department>
                <Salary>4500</Salary>
                <HireDate>2020-04-15</HireDate>
            </Person>
        </People>";
        var result3 = FilterPeopleFromXmlSolver.FilterPeopleFromXml(xmlData);
        Console.WriteLine(result3);

        Console.WriteLine("\n4) FilterEmployees");
        var employees = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018, 5, 1)),
            ("Ayşe", 35, "Finance", 8500m, new DateTime(2019, 3, 15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020, 1, 1))
        };
        var result4 = FilterEmployeesSolver.FilterEmployees(employees);
        Console.WriteLine(result4);   
        
    }
}
