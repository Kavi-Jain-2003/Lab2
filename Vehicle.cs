using System;

namespace Lab2
{
    internal class VehicleExample
    {
        internal static void Run()
        {
            Truck t = new Truck();
            Console.WriteLine("Enter truck details:");
            t.GetTruckData();
            t.DisplayData();

            Bus b = new Bus();
            Console.WriteLine("\nEnter bus details:");
            b.GetBusData();
            b.DisplayData();
        }
    }

    internal class Vehicle
    {
        internal string Make;
        internal string Model;
        internal int Year;

        internal void GetData()
        {
            Console.WriteLine("Enter vehicle make:");
            Make = Console.ReadLine();
            Console.WriteLine("Enter vehicle model:");
            Model = Console.ReadLine();
            Console.WriteLine("Enter vehicle year:");
            Year = Convert.ToInt32(Console.ReadLine());
        }
    }

    internal class Truck : Vehicle
    {
        internal double LoadCapacity;

        internal void GetTruckData()
        {
            GetData();
            Console.WriteLine("Enter load capacity (in tons):");
            LoadCapacity = Convert.ToDouble(Console.ReadLine());
        }

        internal void DisplayData()
        {
            Console.WriteLine($"\nTruck Details:\nMake: {Make}\nModel: {Model}\nYear: {Year}\nLoad Capacity: {LoadCapacity} tons");
        }
    }

    internal class Bus : Vehicle
    {
        internal int SeatingCapacity;

        internal void GetBusData()
        {
            GetData();
            Console.WriteLine("Enter seating capacity:");
            SeatingCapacity = Convert.ToInt32(Console.ReadLine());
        }

        internal void DisplayData()
        {
            Console.WriteLine($"\nBus Details:\nMake: {Make}\nModel: {Model}\nYear: {Year}\nSeating Capacity: {SeatingCapacity} passengers");
        }
    }
}
