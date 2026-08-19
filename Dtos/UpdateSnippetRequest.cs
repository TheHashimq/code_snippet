using System.ComponentModel.DataAnnotations;

public record UpdateSnippetRequest(
    string? Title,
    string? Code,
    string? Language
);