using System.ComponentModel.DataAnnotations;

namespace RelacionamentoEntreTabelas.Dtos
{
    public record EnderecoDto(
        [Required, StringLength(150)] string Rua,
        [Range(1, int.MaxValue)] int Numero);

    public record QuartoDto(int Id, string Descricao);

    public record MoradorDto(int Id, string Nome);

    public class CasaCriacaoDto
    {
        [Required, StringLength(150)]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public EnderecoDto Endereco { get; set; } = null!;

        public List<string> Quartos { get; set; } = new();

        /// <summary>IDs de moradores já cadastrados para reaproveitar no N:M.</summary>
        public List<int> MoradorIds { get; set; } = new();

        /// <summary>Novos moradores a criar e associar.</summary>
        public List<string> NovosMoradores { get; set; } = new();
    }

    public class CasaAtualizacaoDto
    {
        [Required, StringLength(150)]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public EnderecoDto Endereco { get; set; } = null!;

        public List<string> Quartos { get; set; } = new();

        public List<int> MoradorIds { get; set; } = new();
    }

    public record CasaResponseDto(
        int Id,
        string Descricao,
        EnderecoDto Endereco,
        List<QuartoDto> Quartos,
        List<MoradorDto> Moradores);

    public record ServiceResponse<T>(
        bool Sucesso,
        string Mensagem,
        T? Dados);
}