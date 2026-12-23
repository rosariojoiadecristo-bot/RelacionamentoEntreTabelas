namespace RelacionamentoEntreTabelas.Models
{
    public class MoradorModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public List<CasaModel> Casas { get; set; }
    }
}
