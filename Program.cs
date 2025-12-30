using Microsoft.EntityFrameworkCore;
using RazorPages.Data;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add SQL Database Context
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Required for CSS, JS, Images

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
