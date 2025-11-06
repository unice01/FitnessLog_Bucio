using FitnessLog_Bucio.Data;
using FitnessLog_Bucio.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<FitnessDbContext>(options =>
    options.UseInMemoryDatabase("FitnessLogDB"));

builder.Services.AddScoped<IWorkoutService, WorkoutService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Workout}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
