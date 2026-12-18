
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.Data.SqlClient;
using TrisynemaAPI.Data;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with JWT
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// Configure JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                builder.Configuration["Jwt:Key"]!
            )
        ),

        ClockSkew = TimeSpan.Zero
    };

    // Check TokenVersion against the database.
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            string? accountIDClaim =
                context.Principal?.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value;

            string? tokenVersionClaim =
                context.Principal?.FindFirst(
                    "TokenVersion")?.Value;

            if (!int.TryParse(accountIDClaim, out int accountID) ||
                !int.TryParse(tokenVersionClaim, out int tokenVersion))
            {
                context.Fail("Invalid token claims.");
                return;
            }

            try
            {
                DatabaseConnection databaseConnection =
                    new DatabaseConnection();

                using SqlConnection connection =
                    databaseConnection.GetConnection();

                await connection.OpenAsync();

                string query = @"
                    SELECT TokenVersion
                    FROM Accounts
                    WHERE AccountID = @AccountID";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@AccountID", accountID);

                object? result =
                    await command.ExecuteScalarAsync();

                if (result == null ||
                    Convert.ToInt32(result) != tokenVersion)
                {
                    context.Fail("Token is no longer valid.");
                }
            }
            catch
            {
                // Reject authentication if validation cannot be completed.
                context.Fail("Unable to validate token.");
            }
        }
    };
});

var app = builder.Build();

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run("http://0.0.0.0:5234");
