using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace MovieCatalog.Models {
    public class Movie {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100)]
        public required string Title { get; set; }

        [Required(ErrorMessage = "Director is required.")]
        [StringLength(50)]
        public required string Director { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(50)]
        public required string Genre { get; set; }

        [Range(1450, 2025, ErrorMessage = "Year must be between 1450 and 2025.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Rating is required.")]
        [Range(0.0, 10.0, ErrorMessage = "Rating must be between 0 and 10.")]
        public double Rating { get; set; }
    }
}
