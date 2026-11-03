namespace TPApp.Services.OpenApi
{
    /// <summary>Hằng số dùng chung cho Open Data API (/api/v1).</summary>
    public static class OpenApiConstants
    {
        /// <summary>Authentication scheme (HTTP Basic) — tách riêng khỏi cookie Identity.</summary>
        public const string Scheme = "OpenApi";

        public const string PathPrefix = "/api/v1";

        public const string ClaimClientId = "client_id";
        public const string ClaimScope = "scope";

        public const string RateLimitPolicy = "OpenApi";

        public static class Scopes
        {
            public const string Technologies = "technologies";
            public const string Organizations = "organizations";
            public const string Experts = "experts";

            public static readonly string[] All = { Technologies, Organizations, Experts };

            public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>
            {
                [Technologies] = "Công nghệ / Thiết bị / Sản phẩm trí tuệ",
                [Organizations] = "Nhà cung ứng",
                [Experts] = "Chuyên gia",
            };
        }

        /// <summary>Authorization policy name for a scope, e.g. "OpenApi:technologies".</summary>
        public static string PolicyFor(string scope) => $"{Scheme}:{scope}";

        public static class Policies
        {
            public const string Technologies = Scheme + ":" + Scopes.Technologies;
            public const string Organizations = Scheme + ":" + Scopes.Organizations;
            public const string Experts = Scheme + ":" + Scopes.Experts;
            /// <summary>Any authenticated, active client (e.g. danh mục dùng chung).</summary>
            public const string AnyClient = Scheme + ":any";
        }

        public static IEnumerable<string> SplitList(string? value) =>
            (value ?? string.Empty)
                .Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
