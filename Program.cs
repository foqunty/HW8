using System;

namespace HW8
{
    // yakit turleri
    enum FuelType
    {
        Petrol,
        Diesel,
        Electric
    }

    class Vehicle
    {
        public string Brand;
        public string Model;
        public int Year;
        public FuelType Fuel;

        // kac tane arac olusturuldugunu tutar
        public static int Count = 0;

        public Vehicle(string brand, string model, int year, FuelType fuel)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Fuel = fuel;
            Count++;
        }

        public virtual void StartEngine()
        {
            Console.WriteLine("Vehicle engine started.");
        }

        public string Info()
        {
            return Brand + " " + Model + " (" + Year + ", " + Fuel + ")";
        }
    }

    class Car : Vehicle
    {
        public Car(string brand, string model, int year, FuelType fuel) : base(brand, model, year, fuel)
        {
        }

        public override void StartEngine()
        {
            Console.WriteLine("Car engine started. Vroom!");
        }
    }

    class Truck : Vehicle
    {
        public Truck(string brand, string model, int year, FuelType fuel) : base(brand, model, year, fuel)
        {
        }

        public override void StartEngine()
        {
            Console.WriteLine("Truck engine started. Brrrum!");
        }
    }

    class Motorcycle : Vehicle
    {
        public Motorcycle(string brand, string model, int year, FuelType fuel) : base(brand, model, year, fuel)
        {
        }

        public override void StartEngine()
        {
            Console.WriteLine("Motorcycle engine started. Vrrr!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Vehicle[] fleet = new Vehicle[4];
            fleet[0] = new Car("Togg", "T10X", 2024, FuelType.Electric);
            fleet[1] = new Car("Fiat", "Egea", 2022, FuelType.Petrol);
            fleet[2] = new Truck("Ford", "F-MAX", 2023, FuelType.Diesel);
            fleet[3] = new Motorcycle("Yamaha", "MT-07", 2021, FuelType.Petrol);

            foreach (Vehicle v in fleet)
            {
                Console.WriteLine(v.Info());
                v.StartEngine();
                Console.WriteLine();
            }

            Console.WriteLine("Total vehicles: " + Vehicle.Count);

            Console.ReadLine();
        }
    }
}
