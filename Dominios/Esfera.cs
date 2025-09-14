namespace GeoMaster.Dominios
{
    public class Esfera : ICalculos3D
    {
        public double Raio { get; }

        public Esfera(double raio)
        {
            if (raio <= 0) throw new ArgumentException("Raio deve ser positivo.");
            Raio = raio;
        }

        public double CalcularVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(Raio, 3);
        public double CalcularAreaSuperficial() => 4 * Math.PI * Math.Pow(Raio, 2);
    }
}
