using TodoListApp.WebApi.Services.Interfaces;

namespace TodoListApp.WebApi.Services;

public class StubCurrentUserService : ICurrentUserService
{
    public string UserId => "user-1";
}
