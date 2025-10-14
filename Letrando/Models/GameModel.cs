namespace Letrando.Models
{
    public class GameModel
    {
        public int Id { get; private set; }
        public bool NovoJogo { get; private set; }
        public int QuantidadePalavras { get; private set; }
        public int QuantidadeTentativas { get; private set; }
        public int QuantidadeLetras { get; private set; }
        public string? PalavraDoDia { get; private set; }
        public int LinhaSelecionada { get; set; }
        public TentativaModel Tentativa { get; set; }
       
        
        
        /// <summary>
        ///  Default
        /// </summary>
        public GameModel() { 
            this.QuantidadePalavras = 1;
            this.QuantidadeTentativas = 6;
            this.QuantidadeLetras = 5;
            this.PalavraDoDia = string.Empty;
            this.LinhaSelecionada = 0;
            this.Tentativa = new TentativaModel();
        }
        // Destaque para célula selecionada 
        public GameModel(int qtdPalavras, int qtdTentativas, int qtdLetras)
        {
            Validar(qtdPalavras, qtdTentativas, qtdLetras);
            QuantidadePalavras = qtdPalavras;
            QuantidadeTentativas = qtdTentativas;
            QuantidadeLetras = qtdLetras;
            PalavraDoDia = string.Empty;
        }

        private void Validar(int qtdPalavras, int qtdTentativas, int qtdLetras )
        {
            if (qtdPalavras < 1 || qtdPalavras > 10)
                throw new ArgumentException("Quantidade de palavras deve ser entre 1 e 10.");

            if (qtdTentativas < 1 || qtdTentativas > 10)
                throw new ArgumentException("Quantidade de tentativas deve ser entre 1 e 10.");

            if (qtdLetras < 3 || qtdLetras > 10)
                throw new ArgumentException("Quantidade de letras deve ser entre 3 e 10.");
        }

        public void Palavra(string palavra)
        {
            if (string.IsNullOrEmpty(palavra))
                throw new ArgumentException("Palavra não pode ser nula ou vazia.");

            //if (palavra.Length != QuantidadeLetras)
            //    throw new ArgumentException($"Palavra deve ter {QuantidadeLetras} letras.");

            PalavraDoDia = palavra.ToUpper();
        }

        public void Iniciar(bool novoJogo)
        {
            NovoJogo = novoJogo;
        }
    }
}
