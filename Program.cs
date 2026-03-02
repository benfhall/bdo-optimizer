using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<SkillDb>(opt => opt.UseInMemoryDatabase("SkillList"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
var app = builder.Build();

app.MapGet("/skills", async (SkillDb db) =>
    await db.Skills.ToListAsync());

app.MapGet("/skills/{id}", async (int id, SkillDb db) =>
    await db.Skills.FindAsync(id)
        is Skill skill
            ? Results.Ok(skill)
            : Results.NotFound());

app.MapGet("/skills/getDmg/{id}", async (int id, SkillDb db) =>
    await db.Skills.FindAsync(id)
        is Skill skill
            ? Results.Ok(skill.calculateDamage(AddCritRate: 0.58, CritMod: 2.795, AirMod: 1, DownMod: 1))
            : Results.NotFound());

app.MapPost("/skills", async (Skill skill, SkillDb db) =>
{
    db.Skills.Add(skill);
    await db.SaveChangesAsync();

    return Results.Created($"/skills/{skill.Id}", skill);
});

app.Run();
