using Letrando.Models;
using Letrando.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Letrando.Repository.Services
{
    public class PalavraService : IPalavraService
    {
        public List<string> LerPalavrasVálidas()
        {
            List<string> palavrasValidas = new List<string>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            if (string.IsNullOrEmpty(basePath))
                throw new FileNotFoundException("Não encontrado diretório"); 
            //, conjugacoes.txt", "data.txt", "dicio.txt", "palavras.txt", "verbos.txt
            string[] arquivos = { "conjugacoes.txt", "data.txt", "dicio.txt", "palavras.txt", "verbos.txt" };
            //string[] arquivos = { "palavras_5_letras.txt" };

            foreach (string arquivo in arquivos)
            {
                string caminhoCompleto = Path.Combine(basePath, "Data", "Palavras", arquivo);

                if (!File.Exists(caminhoCompleto))
                    throw new FileNotFoundException($"Arquivo {arquivo} não encontrado");

                string[] linhas = File.ReadAllLines(caminhoCompleto);

                foreach (string palavra in linhas)
                {
                    string palavraFormatada = palavra.Trim().ToUpper();
                    if (palavraFormatada.Length == 5 && !palavrasValidas.Contains(palavraFormatada))
                    {
                        palavrasValidas.Add(palavraFormatada);
                    }
                }
            }
            return palavrasValidas;
        }

        public string NormalizarPalavra(string palavra)
        {
            if (string.IsNullOrWhiteSpace(palavra)) return palavra;

            var textoNormalizado = palavra.Normalize(NormalizationForm.FormD);
            var semAcento = new string(textoNormalizado
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            return semAcento.ToLower();
        }

        public string PalavaSecreta()
        {
            return string.Empty;
        }

        public TentativaModel ValidarTentativa(string tentativa, string palavraCorreta)
        {
            char[] letrasCorretasOriginais = palavraCorreta.ToUpper().ToCharArray();
            char[] letrasTentativaOriginal = tentativa.ToUpper().ToCharArray();
            // Normaliza as palavras para comparação
            tentativa = NormalizarPalavra(tentativa.ToUpper());
            palavraCorreta = NormalizarPalavra(palavraCorreta.ToUpper());


            var resultado = new TentativaModel
            {
                Tentativa = tentativa,
                Letras = new List<LetraStatus>()
            };

            char[] letrasTentativa = tentativa.ToCharArray();
            char[] letrasResposta = palavraCorreta.ToCharArray();
            string[] status = new string[letrasTentativa.Length];
            bool[] letrasUsadas = new bool[letrasResposta.Length];

            // 1️⃣ Passo 1: Marcar letras CORRETAS (letra e posição iguais)
            for (int i = 0; i < letrasTentativa.Length; i++)
            {
                if (letrasTentativa[i] == letrasResposta[i])
                {
                    status[i] = "correta";
                    //letrasTentativa[i] = letrasCorretasOriginais[i]; 
                    letrasTentativa[i] = letrasTentativaOriginal[i];
                    letrasUsadas[i] = true; // já usamos essa letra da resposta
                }
            }

            // 2️⃣ Passo 2: Marcar letras que existem mas estão no lugar ERRADO
            for (int i = 0; i < letrasTentativa.Length; i++)
            {
                if (status[i] == "correta")
                    continue; // já tratamos

                bool encontrou = false;

                for (int j = 0; j < letrasResposta.Length; j++)
                {
                    if (!letrasUsadas[j] && letrasTentativa[i] == letrasResposta[j])
                    {
                        encontrou = true;
                        letrasTentativa[i] = letrasTentativaOriginal[i];
                        letrasUsadas[j] = true; // marcar como usada
                        break;
                    }
                }

                status[i] = encontrou ? "posicaoErrada" : "errada";
            }

            // 3️⃣ Passo 3: Montar o retorno final
            for (int i = 0; i < letrasTentativa.Length; i++)
            {
                resultado.Letras.Add(new LetraStatus
                {
                    Letra = letrasTentativa[i],
                    Status = status[i]
                });
            }

            return resultado;
        }
    }
}

