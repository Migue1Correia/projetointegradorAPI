namespace projetointegradorAPI.DTO
{
    public class CriarUsuarioDTO
    {
        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int TipoUsuario { get; set; } 

        public string Senha { get; set; } = string.Empty;

        public string Telefone { get; set; } = string.Empty;

        public string Documeto { get; set; } = string.Empty;

    }
}
