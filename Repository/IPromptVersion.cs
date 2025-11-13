using Domain;
using System;


namespace Repository;

public interface IPromptVersion
{
    IEnumerable<PromptVersion> GetAllPromptVersions(int idPrompt);
    PromptVersion GetLastPromptVersion(int idPrompt);

    void CreateVersion(PromptVersion promptVersion);
}

