using GeoMaster.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GeoMaster.Controllers
{
    [ApiController]
    [Route("api/v1/validacoes")]
    public class ValidacoesController : ControllerBase
    {
        /// <summary>
        /// Verifica se uma forma está contida em outra.
        /// </summary>
        /// <remarks>
        /// Exemplo de corpo:
        /// {
        ///   "formaExterna": { "tipo": "retangulo", "largura": 10, "altura": 10 },
        ///   "formaInterna": { "tipo": "circulo", "raio": 5 }
        /// }
        /// </remarks>
        [HttpPost("forma-contida")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(400)]
        public IActionResult FormaContida([FromBody] ContencaoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Exemplo de lógica simplificada (deve ser expandida conforme regras matemáticas)
                bool resultado = false;

                // Exemplo: círculo dentro de retângulo
                if (dto.FormaExterna is RetanguloDto ret && dto.FormaInterna is CirculoDto circ)
                {
                    resultado = circ.Raio * 2 <= ret.Largura && circ.Raio * 2 <= ret.Altura;
                }
                // Exemplo: retângulo dentro de círculo
                else if (dto.FormaExterna is CirculoDto circExt && dto.FormaInterna is RetanguloDto retInt)
                {
                    double diagonal = Math.Sqrt(Math.Pow(retInt.Largura, 2) + Math.Pow(retInt.Altura, 2));
                    resultado = diagonal <= circExt.Raio * 2;
                }
                // Adicione outras regras conforme necessário

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
