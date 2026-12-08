using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Services;

public class TodoListService : ITodoListService
{
    private readonly TodoListDbContext context;

    public TodoListService(TodoListDbContext context)
    {
        this.context = context;
    }

    public async Task<IReadOnlyList<TodoListDto>> GetByOwnerAsync(string ownerId)
    {
        return await this.context.TodoLists
            .Where(l => l.OwnerId == ownerId)
            .OrderBy(l => l.Title)
            .Select(l => new TodoListDto
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                TasksCount = l.Tasks.Count,
            })
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
