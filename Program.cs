using JewelleryAPI.Configuration;
using JewelleryAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//add controller services
builder.Services.AddControllers();

// add dbcontext service
builder.Services.AddDbContext<ApplicationDbContext>(options=>options.UseNpgsql((builder.Configuration.GetConnectionString("DefaultConnection"))));

//add application level DI
builder.Services.AddApplicationServices();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger ALWAYS
app.UseSwagger();
app.UseSwaggerUI();

// map controller enpoints so swager can detect them
app.MapControllers();

app.Run();