using System;
using Best_Practices.Models;

namespace Best_Practices.ModelBuilders
{
    /// Builder Pattern: construye objetos Car paso a paso.
    /// Permite agregar propiedades por defecto (año actual, combustible, etc.)
    /// sin modificar el constructor de Vehicle, cumpliendo OCP (Open/Closed Principle).
    /// Para agregar las 20 propiedades futuras, solo se añaden métodos Set aquí.
    public class CarBuilder
    {
        // Propiedades con valores por defecto
        public string Brand = "Ford";
        public string Model = "Mustang";
        public string Color = "Red";

        // Propiedad requerida por negocio: año actual por defecto
        public int Year = DateTime.Now.Year;

        // Propiedades por defecto adicionales (sprint actual)
        public double FuelLimit = 60.0; // litros de tanque
        public string FuelType = "Gasolina"; // tipo de combustible
        public string Transmission = "Manual"; // transmisión
        public int Doors = 4; // número de puertas

        // === Métodos fluidos (Fluent Interface) ===

        public CarBuilder SetBrand(string brand)
        {
            Brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            Model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            Color = color;
            return this;
        }

        public CarBuilder SetYear(int year)
        {
            Year = year;
            return this;
        }

        public CarBuilder SetFuelLimit(double fuelLimit)
        {
            FuelLimit = fuelLimit;
            return this;
        }

        public CarBuilder SetFuelType(string fuelType)
        {
            FuelType = fuelType;
            return this;
        }

        public CarBuilder SetTransmission(string transmission)
        {
            Transmission = transmission;
            return this;
        }

        public CarBuilder SetDoors(int doors)
        {
            Doors = doors;
            return this;
        }

        /// Construye y retorna el Car con todas las propiedades configuradas.
        public Car Build()
        {
            return new Car(Color, Brand, Model, Year, FuelLimit);
        }
    }
}
