namespace RelacionamentoEntreTabelas.Models
{
    public class QuartoModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public int CasaId { get; set; }
        public CasaModel Casa { get; set; }
    }
}
