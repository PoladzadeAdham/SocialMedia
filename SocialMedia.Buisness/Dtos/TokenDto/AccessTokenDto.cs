namespace SocialMedia.Buisness.Dtos.TokenDto
{
    public class AccessTokenDto
    {
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpirationDate { get; set; }
    }
}
