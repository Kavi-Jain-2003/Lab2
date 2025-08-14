using System;
using static Lab2.Employee;

namespace Lab2
{
    class Program
    {
        internal static void Main(string[] args)
        {
            Console.WriteLine("Choose what to run:");
            Console.WriteLine("1 - User Profile");
            Console.WriteLine("2 - Vehicle");
            Console.WriteLine("3 - Something else");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    UserProfileExample.Run();
                    break;
                case 2:
                    VehicleExample.Run();
                    break;
                case 3:
                    EmployeeExample.Run();
                    break;
                case 4:
                    StudentExample.Run();
                    break;
                case 5:
                    ProductExample.Run();
                    break;
                case 6:
                    CalculatorExample.Run();
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
