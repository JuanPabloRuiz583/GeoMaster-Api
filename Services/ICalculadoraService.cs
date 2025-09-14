using GeoMaster.DTOs;

namespace GeoMaster.Services
{
    public interface ICalculadoraService
    {
        double CalcularArea(Forma2DDto dto);
        double CalcularPerimetro(Forma2DDto dto);
        double CalcularVolume(Forma3DDto dto);
        double CalcularAreaSuperficial(Forma3DDto dto);
    }
}
