using Lab09.Data;
using Lab09.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BookConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapControllers();

app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Books.Any())
    {
        context.Books.AddRange(
            new Book
            {
                Title = "Lập trình C# cơ bản",
                Author = "Phạm Hồng Phước",
                Price = 150000
            },
            new Book
            {
                Title = "ASP.NET Core Web API",
                Author = "Nguyễn Hoàng Anh",
                Price = 200000
            },
            new Book
            {
                Title = "Entity Framework Core",
                Author = "Trần Minh Đức",
                Price = 180000
            },
            new Book
            {
                Title = "SQL Server từ A đến Z",
                Author = "Đỗ Văn Hiếu",
                Price = 220000
            },
            new Book
            {
                Title = "HTML CSS JavaScript",
                Author = "Võ Minh Tuấn",
                Price = 120000
            }
        );

        context.SaveChanges();
    }
}

app.Run();