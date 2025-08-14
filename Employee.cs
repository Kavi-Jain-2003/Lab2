using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    abstract class Employee
        {
            public string Name;
            public abstract double CalculateSalary();
        }

        // Full-time employee
        class FullTimeEmployee : Employee
        {
            public double MonthlySalary;

            public FullTimeEmployee(string name, double monthlySalary)
            {
                Name = name;
                MonthlySalary = monthlySalary;
            }

            public override double CalculateSalary()
            {
                return MonthlySalary;
            }
        }

        // Part-time employee
        class PartTimeEmployee : Employee
        {
            public double HourlyRate;
            public int HoursWorked;

            public PartTimeEmployee(string name, double hourlyRate, int hoursWorked)
            {
                Name = name;
                HourlyRate = hourlyRate;
                HoursWorked = hoursWorked;
            }

            public override double CalculateSalary()
            {
                return HourlyRate * HoursWorked;
            }
        }

        // Example runner
        internal class EmployeeExample
        {
            internal static void Run()
            {
                FullTimeEmployee fte = new FullTimeEmployee("Alice", 30000);
                PartTimeEmployee pte = new PartTimeEmployee("Bob", 200, 80);

                Console.WriteLine($"{fte.Name}'s Salary: {fte.CalculateSalary()}");
                Console.WriteLine($"{pte.Name}'s Salary: {pte.CalculateSalary()}");
            }
        }
    }
