using Letrando.Models;
using Microsoft.AspNetCore.Mvc;

namespace Letrando.Repository.Interfaces
{
    public interface IPalavraService
    {
        public List<string> LerPalavrasVálidas();
        public TentativaModel ValidarTentativa(string palavra, string palavraCorreta);
        public string NormalizarPalavra(string palavra);
        public string PalavaSecreta();

    }
}
