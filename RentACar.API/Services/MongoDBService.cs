using MongoDB.Driver;
using MongoDB.Bson;
using RentACar.API.Models;
using Microsoft.Extensions.Options;
using RentACar.API.DTOs;

namespace RentACar.API.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<Korisnik> _korisnikCollection;

        public MongoDBService(IOptions<MongoDBSettings> mongoDBSettings) {
            MongoClient client = new MongoClient(mongoDBSettings.Value.ConnectionURI);
            IMongoDatabase database = client.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _korisnikCollection = database.GetCollection<Korisnik>(mongoDBSettings.Value.CollectionName);
        }

        public async Task<List<Korisnik>> GetKorisnik() {
            return await _korisnikCollection.Find(new BsonDocument()).ToListAsync();
        }

        public Korisnik FindUserKorisnik(string username) {
            FilterDefinition<Korisnik> filter = Builders<Korisnik>.Filter.Eq("Username", username);
            return _korisnikCollection.Find(filter).FirstOrDefault();
        }

        public async Task PostKorisnik(Korisnik korisnik) {
            await _korisnikCollection.InsertOneAsync(korisnik);
            return;
        }

        public async Task UpdateKorisnik(AdminDTO request,string id,string hpass) {
            FilterDefinition<Korisnik> filter = Builders<Korisnik>.Filter.Eq("Id",id);
            UpdateDefinition<Korisnik> update = Builders<Korisnik>.Update
                .Set(k => k.KorisnickoIme, request.KorisnickoIme)
                .Set(k => k.PasswordHash, hpass)
                .Set(k => k.Ime, request.Ime)
                .Set(k => k.Prezime, request.Prezime)
                .Set(k => k.Email, request.Email)
                .Set(k => k.BrTelefona, request.BrTelefona)
                .Set(k => k.Role,request.Role);
            await _korisnikCollection.UpdateOneAsync(filter, update);
            return;
        }

        public async Task DeleteKorisnik(string id) {
            FilterDefinition<Korisnik> filter = Builders<Korisnik>.Filter.Eq("Id", id);
            await _korisnikCollection.DeleteOneAsync(filter);
            return;
        }
    }
}
