using Letrando.Models;
using Letrando.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Letrando.Controllers
{
    public class LetrandoController : Controller
    {
        private readonly ILogger<LetrandoController> _logger;
        private readonly IPalavraService _palavraService;
        private readonly IEnumerable<string> _palavrasValidas;
        private readonly string PalavraDoDia ;
        private static GameModel model = new GameModel();

        public LetrandoController(ILogger<LetrandoController> logger, IPalavraService palavraService)
        {
            _logger = logger;
            _palavraService = palavraService;
            
            while (model.PalavraDoDia.Length != 5)
            {
                // Get a random word with 5 characters
                _palavrasValidas = _palavraService.LerPalavrasVálidas();
                var random = new Random();
                var fiveLetterWords = _palavrasValidas.Where(word => word.Length == 5).ToList();
                var randomWord = fiveLetterWords[random.Next(fiveLetterWords.Count)];
                model.Palavra(randomWord);
            }
            //if (model.PalavraDoDia == null || model.PalavraDoDia == string.Empty)
            //{
            //}
        }

        public IActionResult Index()
        {
            //var testePalavra = _palavraService.LerPalavrasVálidas();
            return View(model);
        }
        [HttpPost]
        public JsonResult EnviarTentativa([FromBody] TentativaRequest request)
        {
            var tentativaRetorno = new TentativaModel();

            //if (!_palavrasValidas.Contains(request.Tentativa))
            //{
            //    //tentativaRetorno.Status = "Palavra inválida";
            //    tentativaRetorno.Ganhou = false;
            //    //return tentativaRetorno;
            //}

            var resultado = _palavraService.ValidarTentativa(request.Tentativa, model.PalavraDoDia);

            return Json(resultado);
      
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        [HttpPost]
        public ActionResult SorteiaPalavra()
        {
            // Sorteia uma nova palavra
            SorteiaNovaPalavra();
            return View();
        }

        private void SorteiaNovaPalavra()
        {
            var _palavrasValidas = _palavraService.LerPalavrasVálidas();
            var random = new Random();
            var fiveLetterWords = _palavrasValidas.Where(word => word.Length == 5).ToList();
            var randomWord = fiveLetterWords[random.Next(fiveLetterWords.Count)];
            model.Palavra(randomWord);
        }
    }
}
