using KianApiProject22;
using KianApiProject22.Endpoints;
using KianApiProject22.Presistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Kian.API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    }
    );
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapStudentEndpoints();
//app.MapGet("/api/kian", () => Results.Ok());
//app.MapPost("/api/students", () => "Hello World from POST!");
//app.MapPut("/api/students", () => "Hello World from PUT!");
//app.MapDelete("/api/students", () => "Hello World from DELETE!");
//app.MapGet("/api/students/{id}", (int id) => $"Hello World from GET with ID: {id}!");
//app.MapMethods("/api/students/custom", ["OPTIONS"], () => Results.NoContent());

//app.MapGet("/api/kian", GetAllStudents);
//app.MapGet("/api/kian/{id?:int?}", GetStudentById);



IResult GetAllStudents()
{
    return Results.Ok("Get all students");
}

IResult GetStudentById()
{
    return Results.Ok("Get student by Id");
}



app.Run();
