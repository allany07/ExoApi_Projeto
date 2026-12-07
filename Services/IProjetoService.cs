using ExoApi.DTOs;
using ExoApi.Models;

namespace ExoApi.Services;

public interface IProjetoService
{
    Task<List<Projeto>> ListarAsync();
    Task<Projeto?> ObterPorIdAsync(int id);
    Task<Projeto> CriarAsync(CriarProjetoDto dto);
    Task<Projeto?> AtualizarAsync(int id, AtualizarProjetoDto dto);
    Task<bool> ExcluirAsync(int id);
}
