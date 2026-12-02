using Microsoft.EntityFrameworkCore;
using Ruvelu.Core.Interfaces;
using Ruvelu.Data;
using Ruvelu.Data.Repositories;
using Ruvelu.Data.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<RuveluDbContext>(options =>
 options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

 builder.Services.AddScoped<IProductRepository, ProductRepository>();
 builder.Services.AddScoped<IUserRepository, UserRepository>();
 builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();

 var app = builder.Build();

 if (app.Environment.IsDevelopment())
 {
     app.MapOpenApi();
 }

 app.UseHttpsRedirection();
 app.UseAuthorization();
 app.MapControllers();

 app.Run();