using System;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class UsuarioDto
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O nome do usuário é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O email do usuário é obrigatório")]
    [StringLength(150, ErrorMessage = "O email deve ter no máximo 150 caracteres")]
    [EmailAddress(ErrorMessage = "Formato de email inválido")]
    public string Email { get; set; }
}

public class CriarUsuarioDto
{
    [Required(ErrorMessage = "O nome do usuário é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O email do usuário é obrigatório")]
    [StringLength(150, ErrorMessage = "O email deve ter no máximo 150 caracteres")]
    [EmailAddress(ErrorMessage = "Formato de email inválido")]
    public string Email { get; set; }
}

public class AtualizarUsuarioDto
{
    [Required(ErrorMessage = "O nome do usuário é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O email do usuário é obrigatório")]
    [StringLength(150, ErrorMessage = "O email deve ter no máximo 150 caracteres")]
    [EmailAddress(ErrorMessage = "Formato de email inválido")]
    public string Email { get; set; }
}
