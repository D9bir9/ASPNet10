var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var countries = new Dictionary<int, string>
{
    {1, "United States"},
    {2, "Canada"},
    {3, "United Kingdom"},
    {4, "India"},
    {5, "Japan"}
};

app.MapGet("/countries/{countryId:int?}", async context =>
{
    if (context.Request.RouteValues["countryId"] == null)
    {
        foreach (var (countryId, country) in countries)
        {
            await context.Response.WriteAsync($"{countryId}, {country}\n");
        }  
    }
    int id = Convert.ToInt32(context.Request.RouteValues["countryId"]);
    if (countries.ContainsKey(id))
    {
        await context.Response.WriteAsync($"{countries[id]}");
    }
    if (id < 1 || id > 100)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("The CountryID should be between 1 and 100");
    }
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("No Country");
    }
});

app.Run();
