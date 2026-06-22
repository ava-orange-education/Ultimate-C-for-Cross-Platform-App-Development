namespace PoCJwt
{
    public sealed class TokenOptions
    {
        public string Issuer { get; init; } = default!;
        public string Audience { get; init; } = default!;
        public string Key { get; init; } = default!;
        public TimeSpan AccessTokenLifetime { get; init; } = TimeSpan.FromMinutes(15);
    }
}
