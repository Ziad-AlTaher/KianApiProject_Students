using FluentValidation;
using KianApiProject22.Contracts.DTOs;
using KianApiProject22.Entities;
using KianApiProject22.Presistence;
using KianApiProject22.Repositories;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KianApiProject22.Controllers;
[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{

    //private readonly ApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    public StudentsController(ApplicationDbContext context,IUnitOfWork unitOfWork)
    {
        //_context = context;
        _unitOfWork = unitOfWork;
    }
    // GET: api/Students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAll()
    {
        //some caching can be added here
        //check if data exists in cache
        //if exists return from cache
        //else get from database and store in cache
        var enrollments = await _unitOfWork.Enrollments.GetAllAsync();

        var students =await _unitOfWork.Students.GetAllAsync();
        //cache the data for future requests cacheStudents = students
        return Ok(students);
    }
    // GET: api/Students/2
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid ID");

        var students = await _unitOfWork.Students.GetByIdAsync( id);
        if (students == null)
            return NotFound();

        var st = students.Adapt<ReadStudentDto>();

        return Ok(st);
    }

    // POST: api/Students
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] WriteStudentDto student)//binding from the body of the request to the student object
    {


        //if (student == null)
        //    return BadRequest("Student is null");

        //var validationResult = validator.Validate(student);

        //if (!validationResult.IsValid)
        //{
        //    foreach (var error in validationResult.Errors)
        //    {
        //        ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        //    }
        //    return BadRequest(ModelState);
        //}


        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        try
        {
            var ExistsEmail = await _unitOfWork.Students.IsExistsByEmailAsync(student.Email);
            if (ExistsEmail)
                return Conflict("Email already exists");


            var newStudent = Student.MapFromWriteDto(student);

            _unitOfWork.Students.Add(newStudent);
            await _unitOfWork.Students.SaveChangesAsync();

            return Ok(newStudent);
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return StatusCode(StatusCodes.Status500InternalServerError, "Error creating new student record");
        }
    }

    // PUT: api/Students/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto student)
    {
        if (id <= 0 || student == null)
            return BadRequest("Invalid data");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingStudent = await _unitOfWork.Students.GetByIdAsync(id);
        if (existingStudent == null)
            return NotFound();
        try
        {
            var ExistsEmail = await _unitOfWork.Students.IsExistsByEmailAsync(student.Email , id);
            if (ExistsEmail)
                return Conflict("Email already exists");
            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.DateOfBirth = student.DateOfBirth;
            _unitOfWork.Students.Update(existingStudent);
            await _unitOfWork.Students.SaveChangesAsync();
            return Ok(existingStudent);
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return StatusCode(StatusCodes.Status500InternalServerError, "Error updating student record");
        }
    }

    // DELETE: api/Students/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid ID");
        var existingStudent = await _unitOfWork.Students.GetByIdAsync(id);
        if (existingStudent == null)
            return NotFound();
        try
        {
            _unitOfWork.Students.Remove(id);
            await _unitOfWork.Students.SaveChangesAsync();
            return Ok(new { message = "deleted successfully " });
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting student record");
        }
    }

    //GET : api/Students/search?query=John
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("Query is empty");
        var students = await _unitOfWork.Students.SearchAsync(query);
        return Ok(students);
    }
}
