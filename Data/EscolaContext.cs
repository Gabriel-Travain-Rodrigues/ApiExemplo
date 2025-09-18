using ApiExemplo.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiExemplo.Data
{
    public class EscolaContext : DbContext
    {
        public EscolaContext(DbContextOptions<EscolaContext> options) : base(options) { }
        public DbSet<Aluno> Alunos { get; set; }
    }
}
