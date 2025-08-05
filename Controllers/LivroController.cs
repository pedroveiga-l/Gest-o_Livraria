using GestaoLivraria.Communication.Requests;
using GestaoLivraria.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GestaoLivraria.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LivroController : ControllerBase
{
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status400BadRequest)]
    public IActionResult GetById(int id)
    {
        var response = new Livro
        {
            Id = 1,
            Titulo = "O pequeno príncipe",
            Autor = "Pedro",
            Genero = "Aventura",
            Preco = 40.00,
            Estoque = 10
        };

        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredLivroJson), StatusCodes.Status201Created)]
    public IActionResult Created([FromBody]RequestRegisterLivroJson request)
    {
        var response = new ResponseRegisteredLivroJson
        {
            Id = 1,
            Titulo = request.Titulo,
        };

        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Update([FromRoute] int id, [FromBody] RequestUpdateLivroJson request)
    {
        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Delete([FromRoute] int id)
    {
        return NoContent();
    }
}
