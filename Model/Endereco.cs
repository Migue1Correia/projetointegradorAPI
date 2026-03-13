using projetointegradorAPI.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace projetointegradorAPI.Model
{
    public class Endereco
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo obrigatório")]
        public TipoEndereco TipoEndereco { get; set; } // Propriedade para armazenar o tipo de endereço (residencial ou comercial)

        [Required(ErrorMessage = "Campo obrigatório")]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo obrigatório")]
        [StringLength(10)]

        public string Numero { get; set; } = string.Empty;

        [StringLength(150)]
        public string Complemnto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo obrigatório")]
        [StringLength(100)]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo obrigatório")]
        [StringLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo obrigatório")]
        [StringLength(50)]
        public string Estado { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo obrigatório")]
        [StringLength(9)]

        public string CEP { get; set; } = string.Empty;
         
        public int ClienteId { get; set; } // Chave estrangeira para o cliente associado

        [ForeignKey(nameof(ClienteId))] // Especifica a chave estrangeira para a propriedade de navegação
        [JsonIgnore] // Evita a referência circular durante a serialização JSON
        public Cliente Cliente { get; set; } = null!; // Propriedade de navegação para o cliente associado


    }
}
