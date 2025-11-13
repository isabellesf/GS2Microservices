namespace Repository;
using Domain;

public class RepositoryPrompt : IRepositoryPrompt{

    private readonly DatabaseContext _context;

    public RepositoryPrompt(DatabaseContext context)
    {
        _context = context;
    }
    public void CreatePrompt(Prompt prompt)
    {
        _context.Prompts.Add(prompt);
        _context.SaveChanges();
    }

    public IEnumerable<Prompt> GetAllPrompts()
    {
        return _context.Prompts.ToList();
    }

    public Prompt GetPrompt(int id)
    {
        return _context.Prompts.Find(id)!;
    }

    public void UpdatePrompt(int id, string nome, string conteudo)
    {
        if (_context.Prompts is not null)
        {
            var promptAtivo = _context.Prompts.FirstOrDefault(e => e.id == id);
            promptAtivo!.conteudo = conteudo;
            promptAtivo!.nome = nome;
            promptAtivo.dataModificacao = DateTime.Now;
            _context.Prompts.Update(promptAtivo);
            _context.SaveChanges();
        }
    }
}

