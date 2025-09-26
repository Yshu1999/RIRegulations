using RegulationsMvc.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// HttpClient for the RI SOS Rules API
builder.Services.AddHttpClient<IRegulationsApiClient, RegulationsApiClient>(client =>
{
    // Base address of the RI SOS rules site
    client.BaseAddress = new Uri("https://rules.sos.ri.gov/");
    // Optional: reasonable timeout
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Regulations}/{action=Index}/{id?}");

app.Run();