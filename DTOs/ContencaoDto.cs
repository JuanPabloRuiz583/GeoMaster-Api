using GeoMaster.DTOs;
using System.ComponentModel.DataAnnotations;

public class ContencaoDto
{
    [Required]
    public Forma2DDto FormaExterna { get; set; }

    [Required]
    public Forma2DDto FormaInterna { get; set; }
}
