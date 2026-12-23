using Microsoft.EntityFrameworkCore;
using RelacionamentoEntreTabelas.Data;
using RelacionamentoEntreTabelas.Dtos;
using RelacionamentoEntreTabelas.Interfaces;
using RelacionamentoEntreTabelas.Models;

namespace RelacionamentoEntreTabelas.Services
{
    public class CasaService : ICasaInterface
    {
        private readonly AppDbContext context;
        private readonly ILogger<CasaService> logger;

        public CasaService(AppDbContext context, ILogger<CasaService> logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public async Task<ServiceResponse<CasaResponseDto>> CriarAsync(CasaCriacaoDto dto, CancellationToken ct = default)
        {
            var moradores = await ResolverMoradoresAsync(dto.MoradorIds, dto.NovosMoradores, ct);
            if (!moradores.Sucesso || moradores.Dados is null)
                return new ServiceResponse<CasaResponseDto>(false, moradores.Mensagem, default);

            var casa = new CasaModel
            {
                Descricao = dto.Descricao.Trim(),
                Endereco = new EnderecoModel
                {
                    Rua = dto.Endereco.Rua.Trim(),
                    Numero = dto.Endereco.Numero
                },
                Quartos = dto.Quartos
                    .Where(q => !string.IsNullOrWhiteSpace(q))
                    .Select(q => new QuartoModel { Descricao = q.Trim() })
                    .ToList(),
                Moradores = moradores.Dados
            };

            this.context.Casas.Add(casa);
            await this.context.SaveChangesAsync(ct);

            return new ServiceResponse<CasaResponseDto>(true, "Casa criada com sucesso.", MapToDto(casa));
        }

        public async Task<ServiceResponse<List<CasaResponseDto>>> ListarAsync(CancellationToken ct = default)
        {

            var casas = await this.context.Casas
                .AsNoTracking()
                .Include(c => c.Endereco)
                .Include(c => c.Quartos)
                .Include(c => c.Moradores)
                .OrderBy(c => c.Id)
                .ToListAsync(ct);

            return new ServiceResponse<List<CasaResponseDto>>(
                true,
                casas.Count == 0 ? "Nenhuma casa encontrada." : "Casas listadas com sucesso.",
                casas.Select(MapToDto).ToList());
        }

        public async Task<ServiceResponse<CasaResponseDto>> ObterPorIdAsync(int id, CancellationToken ct = default)
        {
            var casa = await this.context.Casas
                .AsNoTracking()
                .Include(c => c.Endereco)
                .Include(c => c.Quartos)
                .Include(c => c.Moradores)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (casa is null)
                return new ServiceResponse<CasaResponseDto>(false, "Casa não encontrada.", default);

            return new ServiceResponse<CasaResponseDto>(true, "Casa encontrada.", MapToDto(casa));
        }

        public async Task<ServiceResponse<CasaResponseDto>> AtualizarAsync(int id, CasaAtualizacaoDto dto, CancellationToken ct = default)
        {
            var casa = await this.context.Casas
                .Include(c => c.Endereco)
                .Include(c => c.Quartos)
                .Include(c => c.Moradores)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (casa is null)
                return new ServiceResponse<CasaResponseDto>(false, "Casa não encontrada.", default);

            var moradores = await ResolverMoradoresAsync(dto.MoradorIds, Array.Empty<string>(), ct);
            if (!moradores.Sucesso || moradores.Dados is null)
                return new ServiceResponse<CasaResponseDto>(false, moradores.Mensagem, default);

            casa.Descricao = dto.Descricao.Trim();

            if (casa.Endereco is null)
            {
                casa.Endereco = new EnderecoModel();
            }
            casa.Endereco.Rua = dto.Endereco.Rua.Trim();
            casa.Endereco.Numero = dto.Endereco.Numero;

            // Substitui coleção de quartos com validação explícita
            this.context.Quartos.RemoveRange(casa.Quartos);
            casa.Quartos = dto.Quartos
                .Where(q => !string.IsNullOrWhiteSpace(q))
                .Select(q => new QuartoModel { Descricao = q.Trim() })
                .ToList();

            casa.Moradores.Clear();
            foreach (var morador in moradores.Dados)
                casa.Moradores.Add(morador);

            await this.context.SaveChangesAsync(ct);

            return new ServiceResponse<CasaResponseDto>(true, "Casa atualizada com sucesso.", MapToDto(casa));
        }

        public async Task<ServiceResponse<bool>> EliminarAsync(int id, CancellationToken ct = default)
        {
            var casa = await this.context.Casas.FirstOrDefaultAsync(c => c.Id == id, ct);
            if (casa is null)
                return new ServiceResponse<bool>(false, "Casa não encontrada.", false);

            this.context.Casas.Remove(casa);
            await this.context.SaveChangesAsync(ct);

            return new ServiceResponse<bool>(true, "Casa removida com sucesso.", true);
        }

        public async Task<ServiceResponse<List<MoradorDto>>> ListarMoradoresAsync(string? nome = null, CancellationToken ct = default)
        {
            var query = this.context.Moradores.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                var termo = nome.Trim();
                query = query.Where(m => EF.Functions.Like(m.Nome, $"%{termo}%"));
            }

            var moradores = await query
                .OrderBy(m => m.Nome)
                .Select(m => new MoradorDto(m.Id, m.Nome))
                .ToListAsync(ct);

            return new ServiceResponse<List<MoradorDto>>(
                true,
                moradores.Count == 0 ? "Nenhum morador encontrado." : "Moradores listados com sucesso.",
                moradores);
        }

        public async Task<ServiceResponse<List<QuartoDto>>> ListarQuartosDaCasaAsync(int casaId, CancellationToken ct = default)
        {
            var existeCasa = await this.context.Casas.AsNoTracking().AnyAsync(c => c.Id == casaId, ct);
            if (!existeCasa)
                return new ServiceResponse<List<QuartoDto>>(false, "Casa não encontrada.", default);

            var quartos = await this.context.Quartos
                .AsNoTracking()
                .Where(q => q.CasaId == casaId)
                .OrderBy(q => q.Id)
                .Select(q => new QuartoDto(q.Id, q.Descricao))
                .ToListAsync(ct);

            return new ServiceResponse<List<QuartoDto>>(true, "Quartos listados com sucesso.", quartos);
        }

        private async Task<ServiceResponse<List<MoradorModel>>> ResolverMoradoresAsync(
    IEnumerable<int> moradorIds,
    IEnumerable<string> novosNomes,
    CancellationToken ct)
        {
            var idsDistintos = moradorIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            var existentes = idsDistintos.Count == 0
                ? new List<MoradorModel>()
                : await this.context.Moradores
                    .Where(m => idsDistintos.Contains(m.Id))
                    .ToListAsync(ct);

            if (existentes.Count != idsDistintos.Count)
            {
                var faltantes = idsDistintos.Except(existentes.Select(m => m.Id));
                return new ServiceResponse<List<MoradorModel>>(
                    false,
                    $"Morador(es) não encontrado(s): {string.Join(", ", faltantes)}.",
                    default);
            }

            var novos = novosNomes
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => new MoradorModel { Nome = n.Trim() })
                .ToList();

            existentes.AddRange(novos);
            return new ServiceResponse<List<MoradorModel>>(true, "OK", existentes);
        }

        private static CasaResponseDto MapToDto(CasaModel casa) =>
            new(
                casa.Id,
                casa.Descricao,
                new EnderecoDto(casa.Endereco.Rua, casa.Endereco.Numero),
                casa.Quartos.Select(q => new QuartoDto(q.Id, q.Descricao)).ToList(),
                casa.Moradores.Select(m => new MoradorDto(m.Id, m.Nome)).ToList());
    }

}