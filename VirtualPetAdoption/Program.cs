using Microsoft.EntityFrameworkCore;
//using VirtualPetAdoption.Data;
using VirtualPetAdoption.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<PetAdoptionContext>(options => 
        options.UseSqlite(builder.Configuration.GetConnectionString("PetAdoptionContext")));

var app = builder.Build();

// code to run when app start up and makes sure the db is created and up to date
using (var scope = app.Services.CreateScope())
{
    // gives access to all services registered earlier
    var services = scope.ServiceProvider;
    // get an instance of the db context so can talk to db
    var context = services.GetRequiredService<PetAdoptionContext>();
    // check that db exists and has all latest migrations applied
    context.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
