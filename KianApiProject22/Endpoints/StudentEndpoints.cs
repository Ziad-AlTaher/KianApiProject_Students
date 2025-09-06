using KianApiProject22.Contracts.DTOs;
using KianApiProject22.Entities;
using KianApiProject22.Presistence;
using KianApiProject22.Repositories;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KianApiProject22.Endpoints;

public static class StudentEndpoints
{
    public static RouteGroupBuilder MapStudentEndpoints(this WebApplication app)
    {
        var studentGroup = app.MapGroup("/api/minimal/students")
            .WithTags("Students")
            .WithOpenApi();

        //Get: api/minimal/students
        studentGroup.MapGet("/", GetAllStudents)
            .WithName("GetAllStudents")
            .WithSummary("Get all students")
            .Produces<List<Student>>(StatusCodes.Status200OK);

        //Get: api/minimal/students/{id}
        studentGroup.MapGet("/{id:int}", GetStudentById)
            .WithName("GetStudentById")
            .WithSummary("Get a student by ID")
            .Produces<ReadStudentDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        //Post: api/minimal/students
        studentGroup.MapPost("/", CreateStudent)
            .WithName("CreateStudent")
            .WithSummary("Create a new student")
            .Accepts<WriteStudentDto>("application/json")
            .Produces<ReadStudentDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);

        //Put: api/minimal/students/{id}
        studentGroup.MapPut("/{id:int}", UpdateStudent)
            .WithName("UpdateStudent")
            .WithSummary("Update an existing student")
            .Accepts<UpdateStudentDto>("application/json")
            .Produces<ReadStudentDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        //Delete: api/minimal/students/{id}
        studentGroup.MapDelete("/{id:int}", DeleteStudent)
            .WithName("DeleteStudent")
            .WithSummary("Delete a student by ID")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        //Get: api/minimal/students/search?query=abc
        studentGroup.MapGet("/search", SearchStudents)
            .WithName("SearchStudents")
            .WithSummary("Search students by query")
            .Produces<List<Student>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        return studentGroup;
    }


    private static async Task<IResult> GetAllStudents( IStudentRepository studentRepository)
    {
        var students = await studentRepository.GetAllAsync();
        return Results.Ok(students);
    }

    private static async Task<IResult> GetStudentById(int id, IStudentRepository studentRepository, IMapper mapper)
    {
        if (id <= 0)
            return Results.BadRequest("Invalid ID");
        var student = await studentRepository.GetByIdAsync(id);
        if (student == null)
            return Results.NotFound();
        var st = mapper.Map<ReadStudentDto>(student);
        return Results.Ok(st);
    }

    private static async Task<IResult> CreateStudent(WriteStudentDto student, ApplicationDbContext context, IMapper mapper)
    {
        if (student == null)
            return Results.BadRequest("Student is null");
        var entity = mapper.Map<Student>(student);
        await context.Students.AddAsync(entity);
        await context.SaveChangesAsync();
        var st = mapper.Map<ReadStudentDto>(entity);
        return Results.Created($"/api/minimal/students/{st.Id}", st); // Results.Ok(st);
    }
    private static async Task<IResult> UpdateStudent(int id, UpdateStudentDto student, ApplicationDbContext context, IMapper mapper)
    {
        if (id <= 0 || student == null )
            return Results.BadRequest("Invalid ID or Student is null");
        var existingStudent = await context.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (existingStudent == null)
            return Results.NotFound();
        // Map the updated fields from the DTO to the existing entity
        mapper.Map(student, existingStudent);
        context.Students.Update(existingStudent);
        await context.SaveChangesAsync();
        var st = mapper.Map<ReadStudentDto>(existingStudent);
        return Results.Ok(st);
    }
    private static async Task<IResult> DeleteStudent(int id, ApplicationDbContext context)
    {
        if (id <= 0)
            return Results.BadRequest("Invalid ID");
        var existingStudent = await context.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (existingStudent == null)
            return Results.NotFound();
        context.Students.Remove(existingStudent);
        await context.SaveChangesAsync();
        return Results.NoContent();
    }

    private static async Task<IResult> SearchStudents(string query, IStudentRepository studentRepository)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Results.BadRequest("Query cannot be empty");
        var students = await studentRepository.SearchAsync(query);
        return Results.Ok(students);
    }
}
