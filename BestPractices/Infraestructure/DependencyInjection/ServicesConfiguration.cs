using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Best_Practices.Controllers;
using Best_Practices.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // DESPUÉS (correcto - todos los requests comparten la misma colección en memoria)
            // Singleton porque MyVehiclesRepository guarda datos en VehicleCollection (también Singleton)
            // Cuando la BD esté lista: cambiar a services.AddScoped<IVehicleRepository, DBVehicleRepository>();
            services.AddSingleton<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}
