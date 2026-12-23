using RelacionamentoEntreTabelas.Dtos;

namespace RelacionamentoEntreTabelas.Interfaces
{
    public interface ICasaInterface
    {
        Task<ServiceResponse<CasaResponseDto>> CriarAsync(CasaCriacaoDto dto, CancellationToken ct = default);
        Task<ServiceResponse<List<CasaResponseDto>>> ListarAsync(CancellationToken ct = default);
        Task<ServiceResponse<CasaResponseDto>> ObterPorIdAsync(int id, CancellationToken ct = default);
        Task<ServiceResponse<CasaResponseDto>> AtualizarAsync(int id, CasaAtualizacaoDto dto, CancellationToken ct = default);
        Task<ServiceResponse<bool>> EliminarAsync(int id, CancellationToken ct = default);
        Task<ServiceResponse<List<MoradorDto>>> ListarMoradoresAsync(string? nome = null, CancellationToken ct = default);
        Task<ServiceResponse<List<QuartoDto>>> ListarQuartosDaCasaAsync(int casaId, CancellationToken ct = default);
    }
}
