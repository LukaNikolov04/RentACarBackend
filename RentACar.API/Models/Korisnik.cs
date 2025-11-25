using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RentACar.API.Models
{
    public class Korisnik
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("username")]
        public string KorisnickoIme { get; set; } = string.Empty;
        [BsonElement("password")]
        public string PasswordHash { get; set; } = string.Empty;
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int BrTelefona { get; set; }
        [BsonElement("role")]
        public string Role { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

    }
}
