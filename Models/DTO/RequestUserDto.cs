namespace NZWalks.API.Models.DTO
{
    public class RequestUserDto
    {
        public string UserName { get; set; }
        public int Age { get; set; }
        public string Country { get; set; }
        public long PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Role { get; set; }
    }
}
