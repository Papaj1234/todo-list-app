using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Controllers;

public class TodoListsController : Controller
{
    private readonly ITodoListApiClient apiClient;

    public TodoListsController(ITodoListApiClient apiClient)
    {
        this.apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        var lists = await this.apiClient.GetMyListsAsync().ConfigureAwait(false);
        return this.View(lists);
    }
}
