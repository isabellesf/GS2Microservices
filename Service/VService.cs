using Domain;
using Repository;
using System;

namespace Service;

public class VersionamentoPromptsService : IVService
{
    private readonly IRepositoryPrompt _prompt;
    private readonly IPromptVersion _version;
    public VersionamentoPromptsService(IPromptVersion version, IRepositoryPrompt prompt)
    {
        _prompt = prompt;
        _version = version;
    }

    public void AtualizarPrompt(int id, PromptDTO prompt)
    {
        var dataAtual = DateTime.Now;
        var promptAtivo = _prompt.GetPrompt(id);
        var lastVersion = _version.GetLastPromptVersion(id);
        if (promptAtivo != null)
        {
            promptAtivo.nome = prompt.nome ?? promptAtivo.nome;
            promptAtivo.conteudo = prompt.conteudo ?? promptAtivo.contu;

            lastVersion.prompt = promptAtivo;
            lastVersion.dataCriado = dataAtual;
            lastVersion.versaoAnterior = lastVersion.idVersao;
            lastVersion.versao += 1;
            var newId = _versaoRepository.GetAllVersoes().Last().idVersao++;
            ultimaVersaoPrompt.idVersao = newId;

            _promptRepository.UpdatePrompt(promptExistente.id, promptExistente.titulo, promptExistente.texto);
            _versaoRepository.CreateVersaoPrompt(ultimaVersaoPrompt);
        }
        else
        {
            throw new Exception("Prompt não encontrado para atualização.");

        }
    }

    public void CriarPrompt(PromptDTO novoPrompt)
    {
        var data = DateTime.Now;
        var prompt = new Prompt
        {
            autor = novoPrompt.autor ?? "desconhecido",
            titulo = novoPrompt.titulo ?? "prompt novo",
            texto = novoPrompt.texto,
            dataCriacao = data,
            dataAlteracao = null
        };

        var newId = _versaoRepository.GetAllVersoes().Last().idVersao++;

        var versaoPrompt = new Versao
        {
            idVersao = newId,
            prompt = prompt,
            dataCriacao = data,
            numeroVersaoAnterior = null,
            numeroVersaoAtual = 1
        };

        _promptRepository.CreatePrompt(prompt);
        _versaoRepository.CreateVersaoPrompt(versaoPrompt);
    }

    public IEnumerable<PromptVersaoDTO> ListarTodosPromptsDisponiveis()
    {
        var prompts = _promptRepository.GetAllPrompts();
        var promptsDisponiveis = new List<PromptVersaoDTO>();
        foreach (var item in prompts)
        {
            var versao = _versaoRepository.GetUltimaVersaoPrompt(item.id);
            promptsDisponiveis.Add(new PromptVersaoDTO
            {
                autor = item.autor,
                titulo = item.titulo,
                texto = item.texto,
                versaoAtual = versao!.numeroVersaoAtual
            });
        }
        return promptsDisponiveis;
    }
}
