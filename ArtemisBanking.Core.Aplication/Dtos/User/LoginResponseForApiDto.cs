namespace ArtemisBanking.Core.Application.Dtos.User
{
    public class LoginResponseForApiDto
    {
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Identification { get; set; }
        public bool IsActive { get; set; }
        public string? AccessToken { get; set; }

        public bool HasError { get; set; }
        public required List<string> Errors { get; set; }
    }
}