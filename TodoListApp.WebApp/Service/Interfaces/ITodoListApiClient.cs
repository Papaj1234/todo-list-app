using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ITodoListApiClient
{
    Task<IReadOnlyList<TodoListViewModel>> GetMyListsAsync();
}
