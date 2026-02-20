using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoService.Domain.Entities
{
    public class BookDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("isbn")]
        public string Isbn { get; set; } = string.Empty;

        [BsonElement("price")]
        public decimal Price { get; set; }

        [BsonElement("genre")]
        public string Genre { get; set; } = string.Empty;

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("publishedAt")]
        public DateTime PublishedAt { get; set; }

        [BsonElement("authorId")]
        [BsonRepresentation(BsonType.String)]
        public Guid AuthorId { get; set; }

        [BsonElement("authorName")]
        public string AuthorName { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [BsonElement("isDeleted")]
        public bool IsDeleted { get; set; }

        [BsonElement("syncedAt")]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
    }
}
