using Domain;

namespace Repository;

public interface IRepositoryPrompt
{
    IEnumerable<Prompt> GetAllPrompts();
    Prompt GetPrompt(int id);

    void CreatePrompt(Prompt prompt);
    void UpdatePrompt(int id, string nome, string conteudo);
}

