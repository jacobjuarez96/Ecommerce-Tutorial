using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Swagger is no longer maintained and microsoft no longer includes it
//they provide openai, but you have to configure it to get it to 
//behave like openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//this is referred to as middleware
//it's job is to receive http requests, and return http responses
//as a requests comes into our api server, it goes into our "pipeline"
//middleware is software that can do something with that request as it
//comes in throough the pipeline, and as it goes out the pipeline back to the client

//any middleware gets added here
/*
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
not using this because not using openapi()
*/

/*Going to start out with just using https w/out redirection
app.UseHttpsRedirection();
*/

//app.UseAuthorization();

app.MapControllers();

/*we can NOT use dependency injection w something INVOLVING this
very PROGRAM class. DI isn't available until the app is running.
we use the dbitializer class BEFORE the app is actually started.
after we run the app, then we can use the services with DI

*/

DbInitializer.InitDb(app);


app.Run();
