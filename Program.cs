//  Write a program to create a list of employees. Consider a hard coded list.
//  Display all employees who have salary more than $5000 and age < 30.

using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeFilterDemo
{
    // Define the Employee class
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Hardcoded list of employees
            List<Employee> employees = new List<Employee>
            {
                new Employee { Name = "Alice", Age = 25, Salary = 7000 },
                new Employee { Name = "Bob", Age = 32, Salary = 8000 },
                new Employee { Name = "Charlie", Age = 28, Salary = 5500 },
                new Employee { Name = "David", Age = 29, Salary = 4800 },
                new Employee { Name = "Eve", Age = 27, Salary = 6200 }
            };

            // LINQ query to filter employees with Salary > 5000 and Age < 30
            var youngHighEarners = from emp in employees
                                   where emp.Salary > 5000 && emp.Age < 30
                                   select emp;

            // Display results
            Console.WriteLine("Employees with Salary > $5000 and Age < 30:\n");
            foreach (var emp in youngHighEarners)
            {
                Console.WriteLine($"Name: {emp.Name}, Age: {emp.Age}, Salary: ${emp.Salary}");
            }

            Console.ReadLine();
        }
    }
}
