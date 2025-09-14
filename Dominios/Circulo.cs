namespace GeoMaster.Dominios
{
    public class Circulo : ICalculos2D
    {
        public double Raio { get; }

        public Circulo(double raio)
        {
            if (raio <= 0) throw new ArgumentException("Raio deve ser positivo.");
            Raio = raio;
        }

        public double CalcularArea() => Math.PI * Raio * Raio;
        public double CalcularPerimetro() => 2 * Math.PI * Raio;
    }
}
