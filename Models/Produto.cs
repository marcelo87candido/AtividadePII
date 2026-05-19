namespace AtividadePII.Models
{
    public class Produto : Base
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public string Preco { get; set; }
        public string Quantidade { get; set; }
    }
}
