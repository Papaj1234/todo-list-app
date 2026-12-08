namespace TodoListApp.WebApi.Services;

using TodoListApp.WebApi.Models;

public interface ITodoListService
{
    Task<IReadOnlyList<TodoListDto>> GetByOwnerAsync(string ownerId);
}
