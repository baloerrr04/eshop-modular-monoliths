using Basket;
using Catalog;
using Order;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services
    .AddCatalogModule(builder.Configuration)
    .AddBasketModule(builder.Configuration)
    .AddOrderModule(builder.Configuration);

var app = builder.Build();

// configure the http request pipeline
app
    .UseCatalogModule()
    .UseBasketModule()
    .UseOrderModule();



//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();

//app.UseAuthorization();

//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers();
//});

app.Run();
