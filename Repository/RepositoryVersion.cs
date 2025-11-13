using Domain;
using System;

namespace Repository;

public class VersaoRepository : IPromptVersion
{

    private readonly DatabaseContext _context;

    private readonly IRepositoryPrompt _promptRepository;

    public VersaoRepository(DatabaseContext context, IRepositoryPrompt promptRepository)
    {
        _context = context;
        _promptRepository = promptRepository;
    }

    IEnumerable<PromptVersion> IPromptVersion.GetAllPromptVersions(int idPrompt)
    {
        var promptVersions = _context.PromptVersions
            .Where(v => v.prompt.id == idPrompt)
            .ToList();
        return promptVersions;
    }

    PromptVersion IPromptVersion.GetLastPromptVersion(int idPrompt)
    {
        var promptVersion = _context.PromptVersions
            .Where(v => v.prompt.id == idPrompt)
            .OrderByDescending(v => v.dataCriado)
            .FirstOrDefault();
        return promptVersion;
    }

    void IPromptVersion.CreateVersion(PromptVersion promptVersion)
    {
        _context.PromptVersions.Add(promptVersion);
        _context.SaveChanges();
    }

  
}

