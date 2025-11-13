namespace Repository;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {

    }

    public DbSet<Prompt> Prompts { get; set; }
    public DbSet<PromptVersion>  PromptVersions { get; set; }

}