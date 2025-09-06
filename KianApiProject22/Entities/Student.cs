using KianApiProject22.Contracts.DTOs;
using System.ComponentModel.DataAnnotations;

namespace KianApiProject22.Entities;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public DateTime DateOfBirth { get; set; }

    public DateTime EnrollmentDate { get; set; } = DateTime.Now;

    // Navigation property
    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    public static Student MapFromWriteDto(WriteStudentDto student)
    {
        var newStudent = new Student
        {
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            Phone = student.Phone,
            DateOfBirth = student.DateOfBirth,
            EnrollmentDate = student.EnrollmentDate
        };
        return newStudent;
    }

    public ReadStudentDto MapToReadDto()
    {
        return new ReadStudentDto
        {
            Id = this.Id,
            FirstName = this.FirstName,
            LastName = this.LastName,
            Email = this.Email,
            Phone = this.Phone,
            DateOfBirth = this.DateOfBirth,
            EnrollmentDate = this.EnrollmentDate
        };

    }
}