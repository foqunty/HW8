using System;

namespace HW8
{
    // 1. Fuel types
    enum FuelType { Petrol, Diesel, Electric }

    // 2. Base class
    class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public FuelType Fuel { get; set; }

        // 6. Number of vehicles created
        public static int Count { get; private set; }

        public Vehicle(string brand, string model, int year, FuelType fuel)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Fuel = fuel;
            Count++;
        }

        // 3. General engine start message
        public virtual void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model}: Engine is starting...");
        }

        // 5. Returns e.g. "Togg T10X (2024, Electric)"
        public string Info()
        {
            return $"{Brand} {Model} ({Year}, {Fuel})";
        }
    }

    // 4. Derived classes
    class Car : Vehicle
    {
        public Car(string brand, string model, int year, FuelType fuel)
            : base(brand, model, year, fuel) { }

        public override void StartEngine()
        {
            if (Fuel == FuelType.Electric)
                Console.WriteLine($"{Brand} {Model}: Silent electric motor is ready. Bzzz...");
            else
                Console.WriteLine($"{Brand} {Model}: Car engine starts. Vroom!");
        }
    }

    class Truck : Vehicle
    {
        public Truck(string brand, string model, int year, FuelType fuel)
            : base(brand, model, year, fuel) { }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model}: Heavy truck engine roars. BRRRUMM!");
        }
    }

    class Motorcycle : Vehicle
    {
        public Motorcycle(string brand, string model, int year, FuelType fuel)
            : base(brand, model, year, fuel) { }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model}: Motorcycle engine revs. Vrrrm vrrrm!");
        }
    }

    class Program
    {
        static void Main()
        {
            // 7. Fleet
            Vehicle[] fleet =
            {
                new Car("Togg", "T10X", 2024, FuelType.Electric),
                new Car("Fiat", "Egea", 2022, FuelType.Petrol),
                new Truck("Ford", "F-MAX", 2023, FuelType.Diesel),
                new Motorcycle("Yamaha", "MT-07", 2021, FuelType.Petrol)
            };

            Console.WriteLine("=== Transportation Company Fleet ===\n");

            foreach (Vehicle vehicle in fleet)
            {
                Console.WriteLine(vehicle.Info());
                vehicle.StartEngine();
                Console.WriteLine();
            }

            Console.WriteLine($"Total vehicles created: {Vehicle.Count}");
        }
    }
}
