using task_scheduling_management_system.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ITaskStore, TaskStore>();
builder.Services.AddScoped<ITaskFileService, TaskFileService>();
builder.Services.AddScoped<IDynamicProgramming, DynamicProgrammingService>();
builder.Services.AddScoped<IGreedy, Greedy>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tasks}/{action=Index}/{id?}");

app.Run();
