using DeliveryWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<DatabaseService>();

var app = builder.Build();

// configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();