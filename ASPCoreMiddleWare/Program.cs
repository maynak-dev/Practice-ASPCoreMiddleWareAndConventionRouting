var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();

//app.MapDefaultControllerRoute(); -> // Uncomment this line to enable the default controller route by default it'll show the index view of the default controller

//TO Perform other method action other than default controller route(HomeController basically)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=User}/{action=About}/{id?}"
);

//The lines below to enable middleware for request processing

//If MiddleWare is uncommented, then MapControllerRoute will not be executed

//app.Use(async (context, next) =>
//{
//    await context.Response.WriteAsync("Hello from the first middleware!\n");
//    await next(context);
//});

//app.Use(async (context, next) =>
//{
//    await context.Response.WriteAsync("Hello from the second middleware!\n");
//    await next(context);
//});

//app.Run(async (context) =>
//{
//    await context.Response.WriteAsync("Hello from Run Middleware!\n");
//});

// Uncomment the line below to enable the default endpoint
app.Run();
