using System;

namespace GerenciadorTarefasApi.Entities;

public class Tag
{
    public int IdTag { get; set; }
    public string NomeTag { get; set; }

    // Propriedade de navegação
    public ICollection<TarefaTag> TarefaTags { get; set; }
}
