using System.Data;

namespace Domain;

public class Prompt
{

    public int id;
    public string nome;
    public string versao;
    public string conteudo;
    public DateTime criadoEm = DateTime.UtcNow;
    public string autor;
    public DateTime? dataModificacao;
    

}
