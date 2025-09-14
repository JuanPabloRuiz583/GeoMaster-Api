namespace GeoMaster.Dominios
{
    public class Retangulo : ICalculos2D
    {
        public double Largura { get; }
        public double Altura { get; }

        public Retangulo(double largura, double altura)
        {
            if (largura <= 0 || altura <= 0) throw new ArgumentException("Dimensões devem ser positivas.");
            Largura = largura;
            Altura = altura;
        }

        public double CalcularArea() => Largura * Altura;
        public double CalcularPerimetro() => 2 * (Largura + Altura);
    }
}
