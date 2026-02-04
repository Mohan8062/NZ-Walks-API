using Microsoft.AspNetCore.Authentication.JwtBearer; //this act as a gatekeeper check whether the header as token or not and it is used to validate the token
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens; //this is used to create jwt token
using Microsoft.OpenApi.Models;
using NZWalks.API.Data;
using NZWalks.API.Mapping;
using NZWalks.API.Repositories;
using Swashbuckle.AspNetCore;
using System.Text; //in swagger it will create a authorize button where we can give our token



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

#region DBConnectivity

builder.Services.
    AddDbContext<NZWalksDBContext>
    (options => options.UseSqlServer
    (builder.Configuration.GetConnectionString("NZWalksConnection")));

#endregion

//DI for repo
builder.Services.AddScoped<IRegionRepository, RegionRepository>();
builder.Services.AddScoped<IWalksRepository , WalksRepository>();
builder.Services.AddScoped<IimageRepository,imageRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();


//DI for automapper

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));


builder.Services.AddControllers();

builder.Services.AddHttpContextAccessor(); //to create the image url and store it in database



//JWT verification 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // this line tell that our application use JWT Authentication
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters   //set of rules for token validation
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt : Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();



builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NZWalks.API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like this: Bearer {your token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();   
app.UseAuthorization();

app.MapControllers();

app.Run();
