using System.Collections.Generic;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Singletons
{
    /// Singleton Pattern thread-safe usando lock.
    /// Actúa como repositorio en memoria mientras la BD no está lista.
    /// Garantiza una única instancia de la colección en toda la aplicación.
    public class VehicleCollection
    {
        private static VehicleCollection _instance;
        private static readonly object _lock = new object(); // Para thread-safety

        public static VehicleCollection Instance
        {
            get
            {
                // Double-checked locking para eficiencia y seguridad en concurrencia
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new VehicleCollection();
                        }
                    }
                }
                return _instance;
            }
        }

        public ICollection<Vehicle> Vehicles { get; set; }

        private VehicleCollection()
        {
            Vehicles = new List<Vehicle>();
        }
    }
}
