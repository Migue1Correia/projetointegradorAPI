using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projetointegradorAPI.Data;
using projetointegradorAPI.DTO;
using projetointegradorAPI.Model;
namespace projetointegradorAPI.Controllers
{
    [ApiController]
    [Route("api/enderecos")]
    public class EnderecoComtroller : Controller
    {
        private readonly AppDbContext _enderecoDbContext;

        public EnderecoComtroller(AppDbContext context)
        {
            _enderecoDbContext = context;
        }


        [HttpGet("EncontrarEndereco")]
        public async Task<IActionResult> GetAllEnderecos()
        {
            List<Endereco> enderecos = await _enderecoDbContext.Enderecos.ToListAsync();
            return Ok(enderecos);
        }

        [HttpPost("CriarEndereco")]
        public async Task<IActionResult> CriarEndereco([FromBody] CriarEnderecoDTO dadosEndereco)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Cliente? clienteEncontrado = await _enderecoDbContext.Clientes.FirstOrDefaultAsync(cliente => cliente.Documento ==  dadosEndereco.ClienteId);


            if (clienteEncontrado == null)
            {
                return NotFound($"Cliente com ID {dadosEndereco.ClienteId} não encontrado.");
            }

            Endereco novoEndereco = new Endereco
            {
                TipoEndereco = (Enum.TipoEndereco)dadosEndereco.TipoEndereco,
                Logradouro = dadosEndereco.Logradouro,
                Numero = dadosEndereco.Numero,
                Complemnto = dadosEndereco.Complemnto,
                Bairro = dadosEndereco.Bairro,
                Cidade = dadosEndereco.Cidade,
                Estado = dadosEndereco.Estado,
                CEP = dadosEndereco.CEP,
                ClienteId = clienteEncontrado.Id
            };

            _enderecoDbContext.Enderecos.Add(novoEndereco);
            int resultado = await _enderecoDbContext.SaveChangesAsync();

            if (resultado > 0)
            {
                return Created();
            }
            else
            {
                return StatusCode(500, "Ocorreu um erro ao salvar o endereço.");
            }
        }

    }
}
