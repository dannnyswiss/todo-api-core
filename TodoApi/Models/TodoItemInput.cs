using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

/// <summary>What a caller may send. The server assigns ids to new items.</summary>
public class TodoItemInput
{
    public long Id { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = "";

    public bool IsComplete { get; set; }
}
