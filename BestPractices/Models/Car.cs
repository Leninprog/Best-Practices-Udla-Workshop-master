namespace Best_Practices.Models
{
    /// Representación concreta de un automóvil de 4 ruedas.
    /// Hereda de Vehicle cumpliendo LSP (Liskov Substitution Principle).
    public class Car : Vehicle
    {
        public override int Tires
        {
            get => 4;
        }

        public Car(string color, string brand, string model, int year = 0, double fuelLimit = 10)
            : base(color, brand, model, year, fuelLimit) { }
    }
}
