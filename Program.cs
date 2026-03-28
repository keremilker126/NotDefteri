using Microsoft.EntityFrameworkCore;

using NotDefteri.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();  // MVC Views
builder.Services.AddControllers();           // API Controllers

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // JSON serialization ayarları: camelCase property isimleri
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        // Gerekirse indentation ekle (development için)
        options.JsonSerializerOptions.WriteIndented = builder.Environment.IsDevelopment();
    });

// CORS ayarı (Flutter, Postman vb. için)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// SQLite veritabanı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=notedefteri.db"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// CORS aktif
app.UseCors("AllowAll");

app.UseAuthorization();

// MVC ve API endpointleri
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();  // API endpointleri için

app.Run();