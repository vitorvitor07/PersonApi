using Microsoft.EntityFrameworkCore;

namespace PersonApi.Model.Context
{
    public class MSSQLContext : DbContext
    {
        public MSSQLContext(DbContextOptions<MSSQLContext> options): base(options) { } // : faz a função executar outra função antes de seu próprio bloco. "base" faz a função executar primeiramente o contrutor da classe pai (DbContext) com os parametros do metodo contrututor da classe 

        public DbSet<Person> Persons { get; set; }
    }
}

/*
 * Primary Constructor (C# 12 / .NET 8+)

    public class MSSQLContext(DbContextOptions<MSSQLContext> options) : DbContext(options)
    {
        public DbSet<Person> Persons { get; set; }
    }
 */
