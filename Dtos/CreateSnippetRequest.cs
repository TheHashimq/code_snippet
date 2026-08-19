using System.ComponentModel.DataAnnotations;

public record CreateSnippetRequest(
    [Required, MinLength(6), MaxLength(64)]
    string Title,

    [Required]
    string Code,
    [Required]
    string? Language
);