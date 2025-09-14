using GeoMaster.Dominios;
using System.ComponentModel.DataAnnotations;

namespace GeoMaster.DTOs
{
    public class CirculoDto : Forma2DDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public double Raio { get; set; }

        public override ICalculos2D ToModel() => new Circulo(Raio);
    }
}
