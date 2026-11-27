using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(TodoListDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (await context.TodoLists.AnyAsync().ConfigureAwait(false))
        {
            return;
        }

        var now = DateTime.UtcNow;

        var urgent = new Tag { Name = "urgent" };
        var work = new Tag { Name = "work" };
        var personal = new Tag { Name = "personal" };

        var report = new TodoTask
        {
            Title = "Prepare sprint report",
            Description = "Summarize completed stories",
            CreatedDate = now.AddDays(-5),
            DueDate = now.AddDays(3),
            Status = TodoTaskStatus.InProgress,
            AssigneeId = "user-1",
        };
        report.TaskTags.Add(new TodoTaskTag { Tag = urgent });
        report.TaskTags.Add(new TodoTaskTag { Tag = work });
        report.Comments.Add(new Comment { Text = "Started working on it", CreatedDate = now.AddDays(-4), AuthorId = "user-1" });
        report.Comments.Add(new Comment { Text = "Need data from analytics", CreatedDate = now.AddDays(-3), AuthorId = "user-2" });

        var review = new TodoTask
        {
            Title = "Code review",
            Description = "Review pull requests from the team",
            CreatedDate = now.AddDays(-4),
            DueDate = now.AddDays(-1),
            Status = TodoTaskStatus.NotStarted,
            AssigneeId = "user-2",
        };
        review.TaskTags.Add(new TodoTaskTag { Tag = work });

        var groceries = new TodoTask
        {
            Title = "Buy groceries",
            Description = "Milk, bread, eggs",
            CreatedDate = now.AddDays(-3),
            Status = TodoTaskStatus.Completed,
            AssigneeId = "user-1",
        };
        groceries.TaskTags.Add(new TodoTaskTag { Tag = personal });
        groceries.Comments.Add(new Comment { Text = "Done, everything bought", CreatedDate = now.AddDays(-2), AuthorId = "user-1" });

        var lab = new TodoTask
        {
            Title = "Finish OS lab",
            Description = "Lab work on process memory",
            CreatedDate = now.AddDays(-2),
            DueDate = now.AddDays(7),
            Status = TodoTaskStatus.NotStarted,
            AssigneeId = "user-2",
        };

        var workList = new TodoList { Title = "Work", Description = "Tasks related to work projects", OwnerId = "user-1" };
        workList.Tasks.Add(report);
        workList.Tasks.Add(review);
        workList.Shares.Add(new TodoListShare { UserId = "user-2", Role = TodoListRole.Editor });
        workList.Shares.Add(new TodoListShare { UserId = "user-3", Role = TodoListRole.Viewer });

        var homeList = new TodoList { Title = "Home", Description = "Household chores", OwnerId = "user-1" };
        homeList.Tasks.Add(groceries);

        var studyList = new TodoList { Title = "Study", Description = "University assignments", OwnerId = "user-2" };
        studyList.Tasks.Add(lab);
        studyList.Shares.Add(new TodoListShare { UserId = "user-1", Role = TodoListRole.Viewer });

        context.Tags.AddRange(urgent, work, personal);
        context.TodoLists.AddRange(workList, homeList, studyList);

        await context.SaveChangesAsync().ConfigureAwait(false);
    }
}
