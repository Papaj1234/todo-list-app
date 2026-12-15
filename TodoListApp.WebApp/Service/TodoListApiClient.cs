using System.Net.Http.Json;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Services;

public class TodoListApiClient : ITodoListApiClient
{
    private readonly HttpClient httpClient;

    public TodoListApiClient(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<IReadOnlyList<TodoListViewModel>> GetMyListsAsync()
    {
        var lists = await this.httpClient
            .GetFromJsonAsync<List<TodoListViewModel>>("api/todolists")
            .ConfigureAwait(false);

        return lists ?? new List<TodoListViewModel>();
    }
}
