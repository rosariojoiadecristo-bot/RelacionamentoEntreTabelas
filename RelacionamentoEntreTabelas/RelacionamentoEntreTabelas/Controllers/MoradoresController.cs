using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RelacionamentoEntreTabelas.Dtos;
using RelacionamentoEntreTabelas.Interfaces;
using RelacionamentoEntreTabelas.Services;

namespace RelacionamentoEntreTabelas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoradoresController : ControllerBase
    {
        private readonly ICasaInterface casaInterface;
        public MoradoresController(ICasaInterface casaInterface)
        {
            this.casaInterface = casaInterface;
        }

        [HttpGet("ListarMoradores")]
        public async Task<ActionResult<ServiceResponse<List<MoradorDto>>>> Listar([FromQuery] string? nome, CancellationToken ct)
        {
            var result = await this.casaInterface.ListarMoradoresAsync(nome, ct);
            return Ok(result);
        }
    }
}
