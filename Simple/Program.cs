using Microsoft.EntityFrameworkCore;
using Simple.Application.Extension;
using Simple.Infastructure.Data;
using Simple.Infastructure.Extension;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// إضافة DbContext أولاً
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ثم إضافة الخدمات
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(); // تأكد أن هذه لا تضيف DbContext مرة أخرى

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();