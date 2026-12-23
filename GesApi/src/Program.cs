using System.Text;
using gesApi.src.shared.config;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.shared.services;
using gesApi.src.benefitLunch.services;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;
using gesApi.src.shared.utils;
using gesApi.src.shared.utils.utilsInterfaces;
using gesApi.src.shared.data;
using gesApi.src.benefitLunch.data;
using gesApi.src.benefitLunch.data.dataInterface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
 using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using GesApi.src.inventory.data.dataInterface;
using GesApi.src.inventory.data;
using GesApi.src.inventory.services.servicesInterface;
using GesApi.src.inventory.services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GesContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// feijoada  data
builder.Services.AddScoped<IUserAuthData, UserAuthData>();
builder.Services.AddScoped<ITicketsData, TicketData>();
builder.Services.AddScoped<IBuyerData, BuyerData>();
builder.Services.AddScoped<IMealData, MealData>();
builder.Services.AddScoped<IEmployeeData, EmployeeData>();

// fijeoada service
builder.Services.AddScoped<IUserAuthService, UserAuthService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IBuyerService, BuyerService>();
builder.Services.AddScoped<IMealService, MealService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// inventario data
builder.Services.AddScoped<ICategoryData, CategoryData>();
builder.Services.AddScoped<IInventoryData, InventoryData>();
builder.Services.AddScoped<IDonationData, DonationData>();

// inventario service
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IDonationService, DonationService>();

// autenticação de usuário
builder.Services.AddScoped<IAuthenticateUser, AuthenticateUser>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
        )
    };
});

// criptografia de dados
builder.Services.AddScoped<ICryptData, CryptData>();


builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular", p => 
        p.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddAuthorization();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();