using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListsController : ControllerBase
{
    private readonly ITodoListService todoListService;
    private readonly ICurrentUserService currentUser;

    public TodoListsController(ITodoListService todoListService, ICurrentUserService currentUser)
    {
        this.todoListService = todoListService;
        this.currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodoListDto>>> GetMyLists()
    {
        var lists = await this.todoListService
            .GetByOwnerAsync(this.currentUser.UserId)
            .ConfigureAwait(false);

        return this.Ok(lists);
    }
}
