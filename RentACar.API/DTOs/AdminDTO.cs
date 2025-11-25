namespace RentACar.API.DTOs
{
    public class AdminDTO
    {
        public string? Id { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int BrTelefona { get; set; }
        public string KorisnickoIme { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
