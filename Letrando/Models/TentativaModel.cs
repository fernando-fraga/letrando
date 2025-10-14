namespace Letrando.Models
{
    public class TentativaModel
    {
        public string Tentativa { get; set; }
        public List<LetraStatus> Letras { get; set; }
        public bool Ganhou { get; set; }
    }
    public class LetraStatus
    {
        public char Letra { get; set; }
        public string Status { get; set; }
    }

    public class TentativaRequest
    {
        public string Tentativa { get; set; }
    }


}
