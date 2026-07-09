using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>());

        if (context.Movie.Any())
        {
            return;
        }

        context.Movie.AddRange(
            new Movie
            {
                Title = "The Dark Knight",
                ReleaseDate = DateTime.Parse("2008-07-18"),
                Genre = "Action",
                Price = 9.99M,
                Rating = "PG13"
            },
            new Movie
            {
                Title = "Inception",
                ReleaseDate = DateTime.Parse("2010-07-16"),
                Genre = "Sci-Fi",
                Price = 12.99M,
                Rating = "PG13"
            },
            new Movie
            {
                Title = "Interstellar",
                ReleaseDate = DateTime.Parse("2014-11-07"),
                Genre = "Sci-Fi",
                Price = 14.99M,
                Rating = "PG13"
            }
        );

        context.SaveChanges();
    }
}
