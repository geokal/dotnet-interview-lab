# Authentication and Authorization — Quick Notes

## Auth Terminology

| Term | Definition |
|------|------------|
| Authentication | Who are you? (identity verification) |
| Authorization | What can you do? (permissions) |
| Claim | Key-value statement about a user (e.g., "role: admin") |
| Principal | The user's identity with claims |
| Token | Credential proving authentication |

## JWT (JSON Web Token)

- Header (algorithm, type) + Payload (claims) + Signature
- Signed, not encrypted (unless using JWE)
- Stateless — server doesn't store sessions
- Validate: signature, expiry (`exp`), issuer (`iss`), audience (`aud`)
- Never store secrets in JWT payload (base64 encoded, not encrypted)

## Policy-Based Authorization

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy =>
        policy.RequireRole("Admin"));
    options.AddPolicy("Over21", policy =>
        policy.RequireClaim("Age", "21+"));
});
```

- `[Authorize(Policy = "RequireAdmin")]`
- Custom `IAuthorizationRequirement` and `AuthorizationHandler<T>`

## ASP.NET Core Auth Setup

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* token validation */ });
builder.Services.AddAuthorization();
```

- Middleware order: `UseAuthentication` before `UseAuthorization`

## Security Basics

- CORS: configure allowed origins, methods, headers — don't use `AllowAnyOrigin()` with credentials
- Secrets: use `User Secrets` in development, Azure Key Vault / env vars in production
- Input validation: validate all input, use `[FromBody]` with validation
- SQL injection prevention: parameterized queries, EF Core (parameterizes by default)
- Rate limiting: `System.Threading.RateLimiting` in .NET 7+
- HTTPS enforcement in production
