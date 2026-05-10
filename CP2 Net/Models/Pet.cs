namespace CheckPoint002.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Raca { get; set; } = string.Empty;
        public int Idade { get; set; }
        public double Peso { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public string Doencas { get; set; } = string.Empty;
    }
}
