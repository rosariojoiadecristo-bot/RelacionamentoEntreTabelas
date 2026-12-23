using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RelacionamentoEntreTabelas.Data;
using RelacionamentoEntreTabelas.Dtos;
using RelacionamentoEntreTabelas.Models;

namespace RelacionamentoEntreTabelas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BairroController : ControllerBase
    {
        private readonly AppDbContex context;
        public BairroController(AppDbContex context) 
        {
            this.context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CriarCasa(CasaCriacaoDto casa) 
        {
            var novaCasa = new CasaModel
            {
                Descricao = casa.Descricao,
            };

            var endereco = new EnderecoModel
            {
                Rua = casa.Endereco.Rua,
                Numero = casa.Endereco.Numero
            };

            var quartos = casa.Quartos.Select(q => new QuartoModel
            {
                Descricao = q.Descricao,
                Casa = novaCasa
            }).ToList();

            var moradores = casa.Moradores.Select(m => new MoradorModel
            {
                Nome = m.Nome,
                Casas = new List<CasaModel>
                {
                    novaCasa
                }
            }).ToList();

            novaCasa.Endereco = endereco;
            novaCasa.Quartos = quartos;
            novaCasa.Moradores = moradores;

            this.context.Casas.Add(novaCasa);
            await this.context.SaveChangesAsync();

            return Ok(await this.context.Casas.Include(e => e.Endereco).Include(q => q.Quartos).Include(m => m.Moradores).ToListAsync());
        }
    }
}
