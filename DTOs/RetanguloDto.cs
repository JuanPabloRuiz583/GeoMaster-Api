using GeoMaster.Dominios;
using System.ComponentModel.DataAnnotations;

namespace GeoMaster.DTOs
{
    public class RetanguloDto : Forma2DDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public double Largura { get; set; }
        [Required]
        [Range(0.01, double.MaxValue)]
        public double Altura { get; set; }

        public override ICalculos2D ToModel() => new Retangulo(Largura, Altura);
    }
}
