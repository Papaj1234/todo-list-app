namespace TodoListApp.WebApi.Models;

public class TodoListDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int TasksCount { get; } = = string.Empty;
}


/*  public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public ICollection<TodoTask> Tasks { get; } = new List<TodoTask>();

    public ICollection<TodoListShare> Shares { get; } = new List<TodoListShare>();
*/
