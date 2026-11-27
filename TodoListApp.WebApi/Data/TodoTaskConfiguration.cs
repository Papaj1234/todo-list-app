using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Configurations;

public class TodoTaskConfiguration : IEntityTypeConfiguration<TodoTask>
{
    public void Configure(EntityTypeBuilder<TodoTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.Property(t => t.AssigneeId).IsRequired().HasMaxLength(450);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(t => t.Comments)
            .WithOne(c => c.TodoTask)
            .HasForeignKey(c => c.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.TaskTags)
            .WithOne(tt => tt.TodoTask)
            .HasForeignKey(tt => tt.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
