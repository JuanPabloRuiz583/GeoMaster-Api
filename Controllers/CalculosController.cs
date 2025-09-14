using GeoMaster.DTOs;
using GeoMaster.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoMaster.Controllers
{
    [ApiController]
    [Route("api/v1/calculos")]
    public class CalculosController : ControllerBase
    {
        private readonly ICalculadoraService _service;

        public CalculosController(ICalculadoraService service)
        {
            _service = service;
        }

        /// <summary>
        /// Calcula a área de uma forma 2D.
        /// </summary>
        /// <remarks>
        /// Envie no corpo da requisição um JSON com o campo "tipo" e os parâmetros da forma.
        /// 
        /// Exemplos:
        /// Para círculo:
        /// {
        ///   "tipo": "circulo",
        ///   "raio": 5
        /// }
        /// Para retângulo:
        /// {
        ///   "tipo": "retangulo",
        ///   "largura": 10,
        ///   "altura": 5
        /// }
        /// </remarks>
        [HttpPost("area")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        public IActionResult CalcularArea([FromBody] Forma2DDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = _service.CalcularArea(dto);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Calcula o perímetro de uma forma 2D.
        /// </summary>
        /// <remarks>
        /// Envie no corpo da requisição um JSON com o campo "tipo" e os parâmetros da forma.
        /// 
        /// Exemplos:
        /// Para círculo:
        /// {
        ///   "tipo": "circulo",
        ///   "raio": 5
        /// }
        /// Para retângulo:
        /// {
        ///   "tipo": "retangulo",
        ///   "largura": 10,
        ///   "altura": 5
        /// }
        /// </remarks>
        [HttpPost("perimetro")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        public IActionResult CalcularPerimetro([FromBody] Forma2DDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = _service.CalcularPerimetro(dto);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Calcula o volume de uma forma 3D.
        /// </summary>
        /// <remarks>
        /// Envie no corpo da requisição um JSON com o campo "tipo" e os parâmetros da forma.
        /// 
        /// Exemplo para esfera:
        /// {
        ///   "tipo": "esfera",
        ///   "raio": 3
        /// }
        /// </remarks>
        [HttpPost("volume")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        public IActionResult CalcularVolume([FromBody] Forma3DDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = _service.CalcularVolume(dto);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Calcula a área superficial de uma forma 3D.
        /// </summary>
        /// <remarks>
        /// Envie no corpo da requisição um JSON com o campo "tipo" e os parâmetros da forma.
        /// 
        /// Exemplo para esfera:
        /// {
        ///   "tipo": "esfera",
        ///   "raio": 3
        /// }
        /// </remarks>
        [HttpPost("area-superficial")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        public IActionResult CalcularAreaSuperficial([FromBody] Forma3DDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = _service.CalcularAreaSuperficial(dto);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
