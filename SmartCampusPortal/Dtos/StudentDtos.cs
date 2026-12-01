using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Dtos;

public class StudentRequestDto
{
    [Required, StringLength(20, MinimumLength = 3)]
    public string EnrollmentNumber { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Department { get; set; } = string.Empty;

    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; }

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Range(0.0, 10.0, ErrorMessage = "CGPA must be between 0 and 10.")]
    public double Cgpa { get; set; }
}

public class StudentResponseDto
{
    public int Id { get; set; }
    public string EnrollmentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int Semester { get; set; }
    public DateTime DateOfBirth { get; set; }
    public double Cgpa { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StudentQuery
{
    public string? Search { get; set; }
    public string? Department { get; set; }
    public int? Semester { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
