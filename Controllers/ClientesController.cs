using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projetointegradorAPI.Data;
using projetointegradorAPI.DTO;
using projetointegradorAPI.Model;

namespace projetointegradorAPI.Controllers
{

    [ApiController] // Indica que esta classe é um controlador de API

    [Route("api/[controller]")] // Define a rota base para os endpoints deste controlador, onde [controller] é substituído pelo nome do controlador (neste caso, "clientes")
    public class ClientesController : Controller
    {
        private readonly AppDbContext _clienteDbContext; // Declaração de uma variável para acessar o contexto do banco de dados
        public ClientesController(AppDbContext context)
        {
            _clienteDbContext = context;
        }
        // GET: api/clientes referencia o método GetAllClientes
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllClientes()
        {

            List<Cliente> listaClientes = await _clienteDbContext.Clientes.Include(Cliente => Cliente.Enderecos).ToListAsync(); // Obtém a lista de clientes do banco de dados, incluindo os endereços associados a cada cliente

            // retorna uma resposta HTTP 200 OK com os dados dos clientes no corpo da resposta
            return Ok(listaClientes);
        }




        [HttpGet("{id}")] // Define um endpoint GET que aceita um parâmetro de rota "id", permitindo obter um cliente específico pelo ID
        public IActionResult GetById([FromRoute] int id)
        {
            var Clientes = new[] // Utilizando por emquanto dados mockados para exemplificar a resposta da API, futuramente esses dados podem ser obtidos de um banco de dados ou outra fonte de dados
            {
               new { id = 1 , Nome = "Diego Aquila ", Email = "diogo@gmail.com" },
               new { id = 2 , Nome = "Maria Silva ", Email = "maria@gmail.com" },
               new { id = 3 , Nome = "Benjamin ", Email = "ben@gmail.com" },
               new { id = 4 , Nome = "Stephany ", Email = "Stephany@gmail.com" },
               new { id = 5 , Nome = "Joao pedro ", Email = "Joao@gmail.com" },
               new { id = 6 , Nome = "Maria Silva ", Email = "maria@gmail.com" },
               new { id = 7 , Nome = "Maria Silva ", Email = "maria@gmail.com" },

            };

            var IdClientes = Clientes.FirstOrDefault(IdClientes => IdClientes.id == id); // Busca o cliente com o ID correspondente

            if (IdClientes == null) // Verifica se o cliente foi encontrado
            {
                return BadRequest(

                    new
                    {
                        Erro = true,
                        Message = $"Cliente com ID {id} não encontrado."
                    }

                    ); // Retorna clinte n emcontrado no formato JSON

            }
            return Ok(IdClientes);


        }




        [HttpPost("CriarUser")] // Define um endpoint POST para criar um novo cliente

        public async Task<IActionResult> CriarCliente([FromBody] CriarUsuarioDTO criarUsuarioDTO) // Recebe os dados do cliente a ser criado no corpo da requisição
        {
            if (!ModelState.IsValid) // Verifica se os dados recebidos são válidos
            {
                return BadRequest("Dados Invalidos"); // Retorna um erro 400 Bad Request com os detalhes dos erros de validação
            }

            string SenhaCriptografada = BCrypt.Net.BCrypt.HashPassword(criarUsuarioDTO.Senha); // Criptografa a senha usando BCrypt

            Cliente novoCliente = new Cliente
            {
                Nome = criarUsuarioDTO.Nome,
                Email = criarUsuarioDTO.Email,
                Senha = SenhaCriptografada,
                TipoUsuario = (Enum.TipoUsuario)criarUsuarioDTO.TipoUsuario, 
                Telefone = criarUsuarioDTO.Telefone,
                Documento = criarUsuarioDTO.Documeto
            };

            _clienteDbContext.Clientes.Add(novoCliente); // Adiciona o novo cliente ao contexto do banco de dados
            int result = await _clienteDbContext.SaveChangesAsync(); // Salva as alterações no banco de dados

            if (result > 0) // Verifica se a operação de salvamento foi bem-sucedida
            {
                return Ok(new
                {
                    Sucesso = true,
                    Message = "Cliente criado com sucesso."
                }); // Retorna uma resposta de sucesso no formato JSON
            }
            else
            {
                return StatusCode(500, new
                {
                    Erro = true,
                    Message = "Ocorreu um erro ao criar o cliente."
                }); // Retorna um erro 500 Internal Server Error com uma mensagem de erro no formato JSON

            }
        }



    }

}
