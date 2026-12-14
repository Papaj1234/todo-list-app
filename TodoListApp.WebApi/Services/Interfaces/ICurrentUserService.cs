using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Services.Interfaces;

public interface ICurrentUserService
{
    string UserId { get; }
}
