using System.ComponentModel.DataAnnotations;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Dtos;

/// <summary>Used for both creating and editing a service request.</summary>
public class RequestInputDto
{
    [Required, StringLength(150, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public RequestCategory Category { get; set; }

    public RequestPriority Priority { get; set; } = RequestPriority.Medium;

    [Required, StringLength(100)]
    public string Location { get; set; } = string.Empty;
}

public class UpdateStatusDto
{
    [Required]
    public RequestStatus Status { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}

public class AssignDto
{
    [Range(1, int.MaxValue)]
    public int StaffId { get; set; }
}

public class AddCommentDto
{
    [Required, StringLength(1000, MinimumLength = 1)]
    public string Text { get; set; } = string.Empty;
}

public class RatingDto
{
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }

    [StringLength(500)]
    public string? Feedback { get; set; }
}

public class RequestQuery
{
    public RequestStatus? Status { get; set; }
    public RequestCategory? Category { get; set; }
    public RequestPriority? Priority { get; set; }
    public string? Search { get; set; }
    public bool AssignedToMe { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class RequestResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RequestCategory Category { get; set; }
    public RequestPriority Priority { get; set; }
    public RequestStatus Status { get; set; }
    public string Location { get; set; } = string.Empty;
    public int RequesterId { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public int? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }
    public int? Rating { get; set; }
    public string? FeedbackText { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class RequestDetailDto : RequestResponseDto
{
    public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
}

public class CommentDto
{
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorRole { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
