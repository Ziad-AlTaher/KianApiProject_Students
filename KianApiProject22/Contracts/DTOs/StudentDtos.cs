using KianApiProject22.Validators;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KianApiProject22.Contracts.DTOs;


public class StudentDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.Now;
}


public class ReadStudentDto : StudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } 
    public int Age { get; set; } 
}

public class WriteStudentDto : StudentDto
{

}

public class UpdateStudentDto : StudentDto
{

    [JsonIgnore]
    public DateTime EnrollmentDate { get; set; } = DateTime.Now;

}





//\d          # Any digit (0-9)
//\w          # Any word character (a-z, A-Z, 0-9, _)
//\s          # Any whitespace character
//.           # Any character except newline
//[abc]       # Any character: a, b, or c
//[a - z]       # Any lowercase letter
//[A - Z]       # Any uppercase letter
//[0 - 9]       # Any digit
//[^abc]      # Any character except a, b, or c

//^\d+$           # One or more digits (123, 45, 7)
//^[0 - 9]+$        # Alternative syntax



public static class RegexPatterns
{
    public const string NumbersOnly = @"^\d+$";
    public const string PasswordPatern = "(?=(.*[0-9]))(?=.*[\\!@#$%^&*()\\\\[\\]{}\\-_+=~`|:;\"'<>,./?])(?=.*[a-z])(?=(.*[A-Z]))(?=(.*)).{8,}";
    public const string UserName = "^[a-zA-Z0-9-._@+]*$";
    public const string CharactersOnly_Eng = "^[a-zA-Z-_ ]*$";
    public const string CharactersOnly_Ar = "^[\u0600-\u065F\u066A-\u06EF\u06FA-\u06FF ]*$";
    public const string NumbersAndChrOnly_ArEng = "^(?=.*[\u0600-\u065F\u066A-\u06EF\u06FA-\u06FFa-zA-Z])[\u0600-\u065F\u066A-\u06EF\u06FA-\u06FFa-zA-Z0-9 _-]+$0";
    public const string DenySpecialCharacters = "^[^<>!#%$]*$A";
}