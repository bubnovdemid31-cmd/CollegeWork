using System;
using System.Collections.Generic;

class Program
{
    public interface IDrivable
    {
        void Drive();
    }

    public abstract class Vehicle
    {
        protected string brand;
        protected string model;
        protected int year;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public Vehicle(string brand, string model, int year)
        {
            this.brand = brand;
            this.model = model;
            this.year = year;
        }

        public virtual string GetInfo()
        {
            return $"Марка - {brand}, Модель - {model}, год выпуска - {year}";
        }

        public abstract void StartEngine();
    }

    class Car : Vehicle, IDrivable
    {
        private int numberOfDoors;

        public int NumberOfDoors
        {
            get { return numberOfDoors; }
            set { numberOfDoors = value; }
        }

        public Car(string brand, string model, int year, int doors) : base(brand, model, year)
        {
            NumberOfDoors = doors;
        }

        public override string GetInfo()
        {
            string baseInfo = base.GetInfo();
            return $"{baseInfo}, количество дверей - {numberOfDoors}";
        }

        public override void StartEngine()
        {
            Console.WriteLine("Автомобиль: двигатель заведён, готов к поездке.");
        }

        public void Drive()
        {
            Console.WriteLine($"Автомобиль {brand} {model} едет по дороге — комфортно и плавно.");
        }
    }

    class MotorCycle : Vehicle, IDrivable
    {
        private bool hasSider;

        public bool HasSider
        {
            get { return hasSider; }
            set { hasSider = value; }
        }

        public MotorCycle(string brand, string model, int year, bool hasSider) : base(brand, model, year)
        {
            HasSider = hasSider;
        }

        public override string GetInfo()
        {
            string baseInfo = base.GetInfo();
            string sidecarStatus = hasSider ? "С коляской" : "Без коляски";
            return $"{baseInfo}, {sidecarStatus}";
        }

        public override void StartEngine()
        {
            Console.WriteLine("Мотоцикл: двигатель заведён, слышен характерный звук.");
        }

        public void Drive()
        {
            string mode = hasSider ? "с коляской" : "без коляски";
            Console.WriteLine($"Мотоцикл {brand} {model} едет {mode} — манёвренно и быстро.");
        }
    }

    static void Main()
    {
        List<Vehicle> vehicles = new List<Vehicle>
        {
            new Car("Toyota", "Camry", 2021, 4),
            new Car("BMW", "X5", 2020, 4),
            new MotorCycle("Yamaha", "DK", 2019, true),
            new MotorCycle("Kawasaki", "UZET", 2022, false)
        };

        for (int i = 0; i < vehicles.Count; i++)
        {
            vehicles[i].StartEngine();
            Console.WriteLine(vehicles[i].GetInfo());
            Console.WriteLine();
        }

        Console.WriteLine("=== Использование интерфейса IDrivable ===\n");

        foreach (var vehicle in vehicles)
        {
            if (vehicle is IDrivable d)
            {
                d.Drive();
            }
        }
    }
}
