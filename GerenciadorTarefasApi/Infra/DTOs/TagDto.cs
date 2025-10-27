using System;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Infra.DTOs;

public class TagDto
{
    public int IdTag { get; set; }
    public string Nome { get; set; }
}

public class CriarTagDto
{
    [Required(ErrorMessage = "O nome da tag é obrigatório")]
    [StringLength(50, ErrorMessage = "O nome da tag deve ter no máximo 50 caracteres")]
    public string Nome { get; set; }
}
