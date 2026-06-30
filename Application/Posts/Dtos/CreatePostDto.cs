using System.ComponentModel.DataAnnotations;

namespace blog.Application.Posts.Dtos;

public record CreatePostDto
{
    [Required(ErrorMessage = "Tytuł jest wymagany")]
    [MaxLength(200, ErrorMessage = "Tytuł może mieć maksymalnie 200 znaków")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Treść jest wymagana")]
    public string Content { get; init; } = string.Empty;
};