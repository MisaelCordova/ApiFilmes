using ApiFilmes.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiFilmes.Controllers;

[ApiController]
[Route("[Controller]")]
public class FilmesController : ControllerBase
{
    private static List<Filme> filmes = new List<Filme>();
    private static int id = 0;

    public IActionResult AdicionaFilme(
        [FromBody] Filme filme)
    {
        filme.
        filmes.Add(filme);
    }

}
