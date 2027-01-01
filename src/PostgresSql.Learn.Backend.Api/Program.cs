using PostgresSql.Learn.Api;
using PostgresSql.Learn.Api.Startup;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddProblemDetails();

// ------------------------------------------------------------------------------------

var app = builder.Build();

await app.RunDatabaseMigrations();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    //options.RoutePrefix = "swagger";
});

app.UseStatusCodePages();
app.UseExceptionHandler();

app.MapGet(Routes.Health, () => Results.Ok(new
        {
            status = "ok",
            service = "PostgresSql.Learn API is up"
}));

app.Run();
