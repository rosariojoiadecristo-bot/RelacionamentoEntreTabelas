using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RelacionamentoEntreTabelas.Data;
using RelacionamentoEntreTabelas.Dtos;
using RelacionamentoEntreTabelas.Interfaces;
using RelacionamentoEntreTabelas.Models;
using RelacionamentoEntreTabelas.Services;

namespace RelacionamentoEntreTabelas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CasasController : ControllerBase
    {
        private readonly ICasaInterface casaInterface;
        public CasasController(ICasaInterface casaInterface) 
        {
            this.casaInterface = casaInterface;
        }

        [HttpPost("CriarCasa")]
        public async Task<ActionResult<ServiceResponse<CasaResponseDto>>> Criar([FromBody] CasaCriacaoDto dto, CancellationToken ct)
        {
            var result = await this.casaInterface.CriarAsync(dto, ct);
            if (!result.Sucesso || result.Dados is null)
                return BadRequest(result);

            return CreatedAtAction(nameof(ObterPorId), new { id = result.Dados.Id }, result);
        }

        [HttpGet("ListarCasas")]
        public async Task<ActionResult<ServiceResponse<List<CasaResponseDto>>>> Listar(CancellationToken ct = default)
        {
            var result = await this.casaInterface.ListarAsync(ct);
            return Ok(result);
        }

        [HttpGet("ConsultarCasa/{id:int}")]
        public async Task<ActionResult<ServiceResponse<CasaResponseDto>>> ObterPorId(int id, CancellationToken ct)
        {
            var result = await this.casaInterface.ObterPorIdAsync(id, ct);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }

        [HttpPut("AtualizarCasa/{id:int}")]
        public async Task<ActionResult<ServiceResponse<CasaResponseDto>>> Atualizar(int id, [FromBody] CasaAtualizacaoDto dto, CancellationToken ct)
        {
            var result = await this.casaInterface.AtualizarAsync(id, dto, ct);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }

        [HttpDelete("EliminarCasa/{id:int}")]
        public async Task<ActionResult<ServiceResponse<bool>>> Eliminar(int id, CancellationToken ct)
        {
            var result = await this.casaInterface.EliminarAsync(id, ct);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }

        [HttpGet("ListarQuartosCasa{id:int}")]
        public async Task<ActionResult<ServiceResponse<List<QuartoDto>>>> ListarQuartos(int id, CancellationToken ct)
        {
            var result = await this.casaInterface.ListarQuartosDaCasaAsync(id, ct);
            return result.Sucesso ? Ok(result) : NotFound(result);
        }
    }
}
