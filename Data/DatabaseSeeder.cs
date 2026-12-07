using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ExoApiContext db)
    {
        if (!await db.Usuarios.AnyAsync())
        {
            db.Usuarios.Add(new Usuario
            {
                Email = "admin@exoapi.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Perfil = "Admin"
            });
        }

        if (!await db.Projetos.AnyAsync())
        {
            db.Projetos.AddRange(
                new Projeto
                {
                    Nome = "Implantação do sistema",
                    Descricao = "Projeto demonstrativo para validar a API.",
                    Status = "Em andamento",
                    DataInicio = DateTime.UtcNow.Date
                },
                new Projeto
                {
                    Nome = "Modernização do portal",
                    Descricao = "Exemplo de projeto cadastrado inicialmente.",
                    Status = "Planejado"
                });
        }

        await db.SaveChangesAsync();
    }
}
