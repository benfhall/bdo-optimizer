using Microsoft.EntityFrameworkCore;

class SkillDb : DbContext
{
    public SkillDb(DbContextOptions<SkillDb> options)
        : base(options) { }

    public DbSet<Skill> Skills => Set<Skill>();
}