using GomixBakery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GomixBakery.Infrastructure.DataAccess;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GomixBakeryDbContext>();

        if (!await dbContext.Breads.AnyAsync())
        {
            await dbContext.Database.BeginTransactionAsync();
            
            var now = DateTime.Now;

            // Categories
            var categories = new List<Category>
            {
                new() { Name = "Panes tradicionales", IsAvailable = true, DateCreated = now, DateModified = now },
                new() { Name = "Panes integrales y de cereales", IsAvailable = true, DateCreated = now, DateModified = now },
                new() { Name = "Panes especiales", IsAvailable = true, DateCreated = now, DateModified = now },
                new() { Name = "Panes dulces", IsAvailable = true, DateCreated = now, DateModified = now },
            };

            await dbContext.Categories.AddRangeAsync(categories);
            await dbContext.SaveChangesAsync();

            // Breads
            var breads = new List<Bread>
            {
                new() { Name = "Pan campesino", Description = "Pan rústico de corteza crujiente y miga suave.", Recipe = "Mezclar harina, agua, levadura y sal; amasar, dejar levar, formar y hornear hasta dorar.", CategoryId = categories[0].Id, IsAvailable = true, Price = 10, DateCreated = now, DateModified = now },
                new() { Name = "Baguette clásica", Description = "Barra francesa alargada con corteza fina y crujiente.", Recipe = "Mezclar harina, agua, levadura y sal; fermentar, formar barras, hacer cortes y hornear con vapor.", CategoryId = categories[0].Id, IsAvailable = true, Price = 9, DateCreated = now, DateModified = now },
                new() { Name = "Pan integral con semillas", Description = "Pan nutritivo de harina integral y semillas tostadas.", Recipe = "Combinar harina integral, agua, levadura, sal y semillas; amasar, levar en molde y hornear.", CategoryId = categories[1].Id, IsAvailable = true, Price = 8, DateCreated = now, DateModified = now },
                new() { Name = "Pan de centeno", Description = "Pan de sabor profundo elaborado con harina de centeno.", Recipe = "Mezclar harina de centeno, harina de trigo, agua, masa madre y sal; fermentar en molde y hornear.", CategoryId = categories[1].Id, IsAvailable = true, Price = 7, DateCreated = now, DateModified = now },
                new() { Name = "Brioche", Description = "Pan enriquecido, tierno y ligeramente dulce.", Recipe = "Amasar harina, huevos, leche, levadura, azúcar y sal; incorporar mantequilla, levar y hornear.", CategoryId = categories[3].Id, IsAvailable = true, Price = 6, DateCreated = now, DateModified = now },
                new() { Name = "Focaccia de romero", Description = "Pan italiano esponjoso con aceite de oliva y romero.", Recipe = "Preparar una masa hidratada con harina, agua, levadura y sal; levar, añadir aceite y romero, y hornear.", CategoryId = categories[2].Id, IsAvailable = true, Price = 5, DateCreated = now, DateModified = now },
                new() { Name = "Ciabatta", Description = "Pan italiano de miga alveolada y corteza ligera.", Recipe = "Mezclar harina, agua, levadura y sal en una masa húmeda; fermentar, formar sin desgasificar y hornear.", CategoryId = categories[2].Id, IsAvailable = true, Price = 4, DateCreated = now, DateModified = now },
                new() { Name = "Pan de masa madre", Description = "Pan artesanal fermentado lentamente con cultivo natural.", Recipe = "Mezclar harina, agua, masa madre y sal; hacer pliegues, fermentar lentamente, formar y hornear.", CategoryId = categories[0].Id, IsAvailable = true, Price = 11, DateCreated = now, DateModified = now },
                new() { Name = "Pan de ajo y hierbas", Description = "Pan aromático con ajo, perejil y orégano.", Recipe = "Amasar harina, agua, levadura y sal; incorporar ajo y hierbas, dejar levar y hornear.", CategoryId = categories[2].Id, IsAvailable = true, Price = 6, DateCreated = now, DateModified = now },
                new() { Name = "Pan de leche", Description = "Panecillo suave y ligeramente dulce, ideal para desayunos.", Recipe = "Mezclar harina, leche, levadura, azúcar, mantequilla y sal; amasar, levar, formar bollos y hornear.", CategoryId = categories[3].Id, IsAvailable = true, Price = 8, DateCreated = now, DateModified = now },
                new() { Name = "Pan de maíz", Description = "Pan de miga tierna con el sabor característico del maíz.", Recipe = "Combinar harina de maíz, harina de trigo, leche, huevo, mantequilla, polvo de hornear y sal; hornear.", CategoryId = categories[1].Id, IsAvailable = true, Price = 3, DateCreated = now, DateModified = now },
                new() { Name = "Pan de avena y miel", Description = "Pan casero suave con avena y un toque de miel.", Recipe = "Mezclar harina, avena, agua tibia, levadura, miel y sal; amasar, levar en molde y hornear.", CategoryId = categories[1].Id, IsAvailable = true, Price = 9, DateCreated = now, DateModified = now },
                new() { Name = "Pan pita", Description = "Pan plano que se infla al hornearse y forma un bolsillo.", Recipe = "Amasar harina, agua, levadura, aceite y sal; reposar, estirar discos y hornear a temperatura alta.", CategoryId = categories[2].Id, IsAvailable = true, Price = 7, DateCreated = now, DateModified = now },
                new() { Name = "Pretzel", Description = "Pan trenzado de corteza dorada y acabado salado.", Recipe = "Amasar harina, agua, levadura, mantequilla y sal; formar nudos, pasar por agua con bicarbonato y hornear.", CategoryId = categories[2].Id, IsAvailable = true, Price = 10, DateCreated = now, DateModified = now },
                new() { Name = "Pan dulce de canela", Description = "Pan enrollado con relleno aromático de canela y azúcar.", Recipe = "Preparar una masa dulce con harina, leche, levadura, huevo y mantequilla; rellenar con canela y azúcar, enrollar y hornear.", CategoryId = categories[3].Id, IsAvailable = true, Price = 10, DateCreated = now, DateModified = now },
            };

            await dbContext.Breads.AddRangeAsync(breads);
            await dbContext.SaveChangesAsync();
            
            // Statuses
            var statuses = new List<Status>
            {
                new() { Description = "Ordenado" },
                new() { Description = "En Proceso" },
                new() { Description = "Horneado" },
                new() { Description = "Entregado" },
            };
            
            await dbContext.Statuses.AddRangeAsync(statuses);
            await dbContext.SaveChangesAsync();

            await dbContext.Database.CommitTransactionAsync();
        }
    }
}