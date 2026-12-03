
using System;
using System.Collections.Generic;
using System.Linq;

List<Student> students = new List<Student>
{
    new Student("Arun", "CSE", 85),
    new Student("Bala", "ECE", 72),
    new Student("Kavin", "CSE", 92),
    new Student("Rahul", "EEE", 65),
    new Student("Sanjay", "ECE", 78)
};

// WHERE
Console.WriteLine("\n1. Students scoring above 80:");
Console.WriteLine(string.Join("\n",
    students.Where(s => s.Marks >= 80)
    .Select(s => $"{s.Name} - {s.Marks}")));

// SELECT
Console.WriteLine("\n2. Student Names:");
Console.WriteLine(string.Join(", ",
    students.Select(s => s.Name)));

// ORDERBY
Console.WriteLine("\n3. Students sorted by marks:");
Console.WriteLine(string.Join("\n",
    students.OrderBy(s => s.Marks)
    .Select(s => $"{s.Name} - {s.Marks}")));

// GROUPBY
Console.WriteLine("\n4. Students grouped by department:");
Console.WriteLine(string.Join("\n",
    students.GroupBy(s => s.Department)
    .Select(g => $"{g.Key}: {string.Join(", ", g.Select(s => s.Name))}")));

// AGGREGATE
Console.WriteLine("\n5. Average Marks:");
Console.WriteLine(students.Average(s => s.Marks));

Console.WriteLine("\n6. Highest Marks:");
Console.WriteLine(students.Max(s => s.Marks));

Console.WriteLine("\nProject completed successfully!");
