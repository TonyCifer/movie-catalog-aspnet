using MovieCatalog.Models;

namespace MovieCatalog.Tests;

public class MovieTests
{
    [Fact]
    public void MovieSetTitle()
    {
        var movie = new Movie
        {
            Title = "Schindler's List",
            Director = "Steven Spielberg",
            Genre = "Drama",
            Year = 1993,
            Rating = 9.0
        };

        Assert.Equal("Schindler's List", movie.Title);
    }

    [Fact]
    public void MovieSetDirector()
    {
        var movie = new Movie
        {
            Title = "Inception",
            Director = "Christopher Nolan",
            Genre = "Sci-Fi",
            Year = 2010,
            Rating = 8.8
        };

        Assert.Equal("Christopher Nolan", movie.Director);
    }

    [Fact]
    public void MovieSetGenre()
    {
        var movie = new Movie
        {
            Title = "Interstellar",
            Director = "Christopher Nolan",
            Genre = "Sci-Fi",
            Year = 2014,
            Rating = 8.7
        };

        Assert.Equal("Sci-Fi", movie.Genre);
    }

    [Fact]
    public void MovieSetYear()
    {
        var movie = new Movie
        {
            Title = "Resevoir Dogs",
            Director = "Quentin Tarantino",
            Genre = "Crime",
            Year = 1992,
            Rating = 8.3
        };

        Assert.Equal(1992, movie.Year);
    }

    [Fact]
    public void MovieSetRating()
    {
        var movie = new Movie
        {
            Title = "The Dark Knight",
            Director = "Christopher Nolan",
            Genre = "Action",
            Year = 2008,
            Rating = 9.0
        };

        Assert.Equal(9.0, movie.Rating);
    }
}
