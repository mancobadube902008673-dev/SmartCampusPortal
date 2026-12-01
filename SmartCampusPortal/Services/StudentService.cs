using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Exceptions;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Services;

public interface IStudentService
{
    Task<PagedResult<StudentResponseDto>> GetAllAsync(StudentQuery query);
    Task<StudentResponseDto> GetByIdAsync(int id);
    Task<StudentResponseDto> CreateAsync(StudentRequestDto dto);
    Task<StudentResponseDto> UpdateAsync(int id, StudentRequestDto dto);
    Task DeleteAsync(int id);
}

/// <summary>Student CRUD from Practical 10, now protected by roles.</summary>
public class StudentService : IStudentService
{
    private readonly AppDbContext _db;

    public StudentService(AppDbContext db) => _db = db;

    public async Task<PagedResult<StudentResponseDto>> GetAllAsync(StudentQuery q)
    {
        var page = q.Page < 1 ? 1 : q.Page;
        var pageSize = q.PageSize < 1 ? 10 : Math.Min(q.PageSize, 100);

        IQueryable<Student> query = _db.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();
            query = query.Where(x => x.FirstName.ToLower().Contains(s)
                                  || x.LastName.ToLower().Contains(s)
                                  || x.Email.ToLower().Contains(s)
                                  || x.EnrollmentNumber.ToLower().Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(q.Department))
        {
            var d = q.Department.Trim().ToLower();
            query = query.Where(x => x.Department.ToLower() == d);
        }
        if (q.Semester.HasValue)
        {
            var sem = q.Semester.Value;
            query = query.Where(x => x.Semester == sem);
        }

        var total = await query.CountAsync();
        var students = await query.OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<StudentResponseDto>
        {
            Items = students.Select(ToDto).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<StudentResponseDto> GetByIdAsync(int id)
    {
        var s = await _db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) throw new NotFoundException($"Student with id {id} was not found.");
        return ToDto(s);
    }

    public async Task<StudentResponseDto> CreateAsync(StudentRequestDto dto)
    {
        await EnsureUniqueAsync(dto, 0);
        var s = new Student { CreatedAt = DateTime.UtcNow };
        Apply(s, dto);
        _db.Students.Add(s);
        await _db.SaveChangesAsync();
        return ToDto(s);
    }

    public async Task<StudentResponseDto> UpdateAsync(int id, StudentRequestDto dto)
    {
        var s = await _db.Students.FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) throw new NotFoundException($"Student with id {id} was not found.");
        await EnsureUniqueAsync(dto, id);
        Apply(s, dto);
        await _db.SaveChangesAsync();
        return ToDto(s);
    }

    public async Task DeleteAsync(int id)
    {
        var s = await _db.Students.FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) throw new NotFoundException($"Student with id {id} was not found.");
        _db.Students.Remove(s);
        await _db.SaveChangesAsync();
    }

    // ignoreId = 0 on create (no row has Id 0), the student's own id on update.
    private async Task EnsureUniqueAsync(StudentRequestDto dto, int ignoreId)
    {
        var email = dto.Email.Trim().ToLower();
        var enrollment = dto.EnrollmentNumber.Trim();

        if (await _db.Students.AnyAsync(x => x.Email == email && x.Id != ignoreId))
            throw new ConflictException($"A student with email '{email}' already exists.");
        if (await _db.Students.AnyAsync(x => x.EnrollmentNumber == enrollment && x.Id != ignoreId))
            throw new ConflictException($"A student with enrollment number '{enrollment}' already exists.");
    }

    private static void Apply(Student s, StudentRequestDto dto)
    {
        s.EnrollmentNumber = dto.EnrollmentNumber.Trim();
        s.FirstName = dto.FirstName.Trim();
        s.LastName = dto.LastName.Trim();
        s.Email = dto.Email.Trim().ToLower();
        s.Department = dto.Department.Trim();
        s.Semester = dto.Semester;
        s.DateOfBirth = dto.DateOfBirth;
        s.Cgpa = dto.Cgpa;
    }

    private static StudentResponseDto ToDto(Student s) => new StudentResponseDto
    {
        Id = s.Id,
        EnrollmentNumber = s.EnrollmentNumber,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        Department = s.Department,
        Semester = s.Semester,
        DateOfBirth = s.DateOfBirth,
        Cgpa = s.Cgpa,
        CreatedAt = s.CreatedAt
    };
}
