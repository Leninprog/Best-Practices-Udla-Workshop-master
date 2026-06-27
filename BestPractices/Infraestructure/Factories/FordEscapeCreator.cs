using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// Factory Method para crear el Ford Escape.
    /// Cumple OCP: se agrega un nuevo modelo sin modificar código existente.
    /// Para agregar más modelos en el futuro, solo se crea un nuevo Creator.
    public class FordEscapeCreator : Creator
    {
        public override Vehicle Create()
        {
            // Usa el Builder para configurar el Escape con sus propiedades específicas
            var builder = new CarBuilder();
            return builder.SetModel("Escape").SetColor("Red").SetBrand("Ford").Build();
        }
    }
}
