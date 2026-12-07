using ExoApi.Data;
using ExoApi.DTOs;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Services;

public class ProjetoService(ExoApiContext context) : IProjetoService
{
    public Task<List<Projeto>> ListarAsync() =>
        context.Projetos.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public Task<Projeto?> ObterPorIdAsync(int id) =>
        context.Projetos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Projeto> CriarAsync(CriarProjetoDto dto)
    {
        ValidarDatas(dto.DataInicio, dto.DataFim);
        var projeto = new Projeto
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Status = dto.Status,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim
        };
        context.Projetos.Add(projeto);
        await context.SaveChangesAsync();
        return projeto;
    }

    public async Task<Projeto?> AtualizarAsync(int id, AtualizarProjetoDto dto)
    {
        ValidarDatas(dto.DataInicio, dto.DataFim);
        var projeto = await context.Projetos.FindAsync(id);
        if (projeto is null) return null;

        projeto.Nome = dto.Nome.Trim();
        projeto.Descricao = dto.Descricao?.Trim();
        projeto.Status = dto.Status;
        projeto.DataInicio = dto.DataInicio;
        projeto.DataFim = dto.DataFim;
        await context.SaveChangesAsync();
        return projeto;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var projeto = await context.Projetos.FindAsync(id);
        if (projeto is null) return false;

        context.Projetos.Remove(projeto);
        await context.SaveChangesAsync();
        return true;
    }

    private static void ValidarDatas(DateTime? inicio, DateTime? fim)
    {
        if (inicio.HasValue && fim.HasValue && fim.Value.Date < inicio.Value.Date)
            throw new ArgumentException("A data final não pode ser anterior à data inicial.");
    }
}
