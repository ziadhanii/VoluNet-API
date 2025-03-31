using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Core.DTOs;

public class PostDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string? ImageUrl { get; set; }
    public string AuthorId { get; set; }
    public string AuthorName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int CommentsCount { get; set; }
    public int LikesCount { get; set; }
}

public class CreatePostDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    [MaxLength(5000)]
    public string Content { get; set; }

    public IFormFile? Image { get; set; }
}

public class UpdatePostDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    [MaxLength(5000)]
    public string Content { get; set; }

    public IFormFile? Image { get; set; }
}

public class PostToReturnDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string AuthorId { get; set; }
    public string AuthorName { get; set; }
    public string? AuthorPicture { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
    public bool IsAuthor { get; set; }
    public string TimeAgo { get; set; }
    public bool IsEdited { get; set; }
}

public class CreateCommentDto
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }
}

public class UpdateCommentDto
{
    [MaxLength(1000)]
    public string Content { get; set; }
}

public class CommentToReturnDto
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string AuthorId { get; set; }
    public string AuthorName { get; set; }
    public string? AuthorPicture { get; set; }
    public bool IsEdited { get; set; }
    public string TimeAgo { get; set; }
}

public class CreateReportDto
{
    [Required]
    [MaxLength(500)]
    public string Reason { get; set; }
}

public class ReportToReturnDto
{
    public int Id { get; set; }
    public string Reason { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsResolved { get; set; }
    public string? Resolution { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string ReporterId { get; set; }
    public string ReporterName { get; set; }
    public string? ReporterPicture { get; set; }
    public string TimeAgo { get; set; }
} 

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int PostId { get; set; }
    public string AuthorId { get; set; }
    public string AuthorName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

