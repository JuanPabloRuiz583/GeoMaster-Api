using GeoMaster.DTOs;

namespace GeoMaster.Services
{
    public class CalculadoraService : ICalculadoraService
    {
        public double CalcularArea(Forma2DDto dto) => dto.ToModel().CalcularArea();
        public double CalcularPerimetro(Forma2DDto dto) => dto.ToModel().CalcularPerimetro();
        public double CalcularVolume(Forma3DDto dto) => dto.ToModel().CalcularVolume();
        public double CalcularAreaSuperficial(Forma3DDto dto) => dto.ToModel().CalcularAreaSuperficial();
    }
}
