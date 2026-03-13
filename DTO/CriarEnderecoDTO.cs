namespace projetointegradorAPI.DTO
{
    public class CriarEnderecoDTO
    {
        public int TipoEndereco { get; set; } // Propriedade para armazenar o tipo de endereço (residencial ou comercial)
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemnto { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string CEP { get; set; } = string.Empty;
        public string ClienteId { get; set; } = string.Empty; // Propriedade para armazenar o ID do cliente associado
    }
}
