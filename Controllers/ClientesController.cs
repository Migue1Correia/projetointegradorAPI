using Microsoft.AspNetCore.Mvc;

namespace projetointegradorAPI.Controllers
{

    [ApiController] // Indica que esta classe é um controlador de API

    [Route("api/[controller]")] // Define a rota base para os endpoints deste controlador, onde [controller] é substituído pelo nome do controlador (neste caso, "clientes")
    public class ClientesController : Controller
    {
        // GET: api/clientes referencia o método GetAllClientes
        [HttpGet("GetAll")]
        public IActionResult GetAllClientes()
        {

            var Clientes = new[] // Utilizando por emquanto dados mockados para exemplificar a resposta da API, futuramente esses dados podem ser obtidos de um banco de dados ou outra fonte de dados
            {
               new { id = 1 , Nome = "Diego Aquila ", Email = "diogo@gmail.com" },
               new { id = 2 , Nome = "Maria Silva ", Email = "maria@gmail.com" },

            };

            // retorna uma resposta HTTP 200 OK com os dados dos clientes no corpo da resposta
            return Ok(Clientes);
        }


        [HttpGet("{id}")] // Define um endpoint GET que aceita um parâmetro de rota "id", permitindo obter um cliente específico pelo ID
        public IActionResult GetById([FromRoute]int id)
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

    }

}
