using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services.Interfaces;

public interface ITodoListService
{
    Task<IReadOnlyList<TodoListDto>> GetByOwnerAsync(string ownerId);
}
