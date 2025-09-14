using GeoMaster.Dominios;
using System.ComponentModel.DataAnnotations;

namespace GeoMaster.DTOs
{
    public class EsferaDto : Forma3DDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public double Raio { get; set; }

        public override ICalculos3D ToModel() => new Esfera(Raio);
    }
}
