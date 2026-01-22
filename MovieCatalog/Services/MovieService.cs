using MovieCatalog.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Options;

namespace MovieCatalog.Services
{
    public class MovieService
    {
        private readonly IMongoCollection<Movie> _movies;

        public MovieService(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _movies = database.GetCollection<Movie>(settings.Value.MoviesCollectionName);
        }

        public List<Movie> Get() => _movies.Find(movie => true).ToList();

        public Movie? Get(string id) => _movies.Find(movie => movie.Id == id).FirstOrDefault();

        public Movie Create(Movie movie)
        {
            _movies.InsertOne(movie);
            return movie;
        }

        public void Update(string id, Movie movieIn) => _movies.ReplaceOne(movie => movie.Id == id, movieIn);

        public void Remove(string id) => _movies.DeleteOne(movie => movie.Id == id);
    }
}
