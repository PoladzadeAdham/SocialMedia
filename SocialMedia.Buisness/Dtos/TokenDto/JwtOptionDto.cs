namespace SocialMedia.Buisness.Dtos.TokenDto
{
    public class JwtOptionDto
    {
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpireDate { get; set; }
    }
}
