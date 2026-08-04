using BE.Entities;

namespace BE.Database;

public static class DbSeeder
{
    public static void SeedData(SolarFlowDbContext context)
    {
        if (context.Tasks.Any())
        {
            return;
        }

        var today = DateTime.UtcNow.Date;

        var tasks = new List<TaskEntity>
        {
            new TaskEntity
            {
                Id = Guid.Parse("d1f3b378-c113-4db8-8422-9218d6a78211"),
                Title = "Design SolarFlow Dashboard Architecture",
                Description = "Create interactive wireframes using Figma and layout nested route schema.",
                Status = "in-progress",
                Priority = "high",
                Category = "design",
                DueDate = today.AddDays(2),
                CreatedAt = DateTime.UtcNow.AddMinutes(-60)
            },
            new TaskEntity
            {
                Id = Guid.Parse("e2f4c489-d224-5ec9-9533-0329e7b89322"),
                Title = "Configure Workspace Dark Mode SCSS Variables",
                Description = "Redefine theme tokens in global stylesheet, mapping warm solar highlights.",
                Status = "review",
                Priority = "medium",
                Category = "design",
                DueDate = today.AddDays(1),
                CreatedAt = DateTime.UtcNow.AddMinutes(-45)
            },
            new TaskEntity
            {
                Id = Guid.Parse("f3f5d59a-e335-6fd0-a644-143af8c90433"),
                Title = "Develop Reactive State Caching Service",
                Description = "Integrate BehaviorSubject streams with combineLatest filter pipes.",
                Status = "done",
                Priority = "high",
                Category = "dev",
                DueDate = today.AddDays(-1),
                CreatedAt = DateTime.UtcNow.AddMinutes(-30)
            },
            new TaskEntity
            {
                Id = Guid.Parse("a4a6e6ab-f446-70e1-b755-254bf9da1544"),
                Title = "Establish Nested Route Layout Outlets",
                Description = "Define Angular router structure separating sidebar layouts from list grids.",
                Status = "todo",
                Priority = "low",
                Category = "dev",
                DueDate = today.AddDays(5),
                CreatedAt = DateTime.UtcNow.AddMinutes(-15)
            },
            new TaskEntity
            {
                Id = Guid.Parse("b5b7f7bc-0557-81f2-c866-365cf0eb2655"),
                Title = "Set up CI Build Verification Pipeline",
                Description = "Write GitHub Actions workflow yaml with node dependency cache rules.",
                Status = "todo",
                Priority = "medium",
                Category = "work",
                DueDate = today.AddDays(4),
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }
}
