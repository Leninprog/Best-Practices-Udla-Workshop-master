using System;

namespace Best_Practices.Models
{
    /// Clase base abstracta para todos los vehículos.
    /// Cumple SRP: solo maneja estado y comportamiento del vehículo.
    public abstract class Vehicle : IVehicle
    {
        #region Private properties
        private bool _isEngineOn { get; set; }
        #endregion

        #region Properties
        public readonly Guid ID;
        public virtual int Tires { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; } // Año del vehículo (requerido por negocio)
        public double Gas { get; set; }
        public double FuelLimit { get; set; }
        #endregion

        #region Constructors
        public Vehicle(
            string color,
            string brand,
            string model,
            int year = 0,
            double fuelLimit = 10
        )
        {
            ID = Guid.NewGuid();
            Color = color;
            Brand = brand;
            Model = model;
            // Si no se pasa año, se usa el año actual por defecto
            Year = year == 0 ? DateTime.Now.Year : year;
            FuelLimit = fuelLimit;
        }
        #endregion

        #region Methods
        public void AddGas()
        {
            if (Gas <= FuelLimit)
            {
                Gas += 0.1;
            }
            else
            {
                throw new Exception("Gas Full");
            }
        }

        public void StartEngine()
        {
            if (_isEngineOn)
                throw new Exception("Engine is already on");
            if (NeedsGas())
                throw new Exception("No enough gas. You need to go to Gas Station");
            _isEngineOn = true;
        }

        public bool NeedsGas() => !(Gas > 0);

        public bool IsEngineOn() => _isEngineOn;

        public void StopEngine()
        {
            if (!_isEngineOn)
                throw new Exception("Engine already stopped");
            _isEngineOn = false;
        }
        #endregion
    }
}
