using Microsoft.EntityFrameworkCore;
using ToDoListApp.Contracts.Tasks.Requests;
using ToDoListApp.Entites;

namespace ToDoListApp.Services
{
    public class TasksService(AppDbContext context) : ITaskService
    {
        private readonly AppDbContext context = context;

        // Creates a new task based on the incoming request.
        public async Task<ToDoTask> CreateTaskAsync(CreateTaskRequest taskRequest)
        {
            var task = new ToDoTask
            {
                Title = taskRequest.Title,
                Description = taskRequest.Description,
                IsCompleted = taskRequest.IsCompleted
            };

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            return task;
        }

        // Gets all tasks.
        public async Task<IEnumerable<ToDoTask>> GetAllTasksAsync()
        {
            var tasks = await context.ToDoTasks.ToListAsync();
            return tasks;

        }

        // Gets a single task by its id.
        public async Task<ToDoTask> GetTaskByIdAsync(int id)
        {
            var task = await context.ToDoTasks.FindAsync(id);
            return task;
        }

        // Updates an existing task by its id using the incoming request.
        public async Task<ToDoTask> UpdateTaskAsync(int id, UpdateTaskRequest taskRequest)
        {
            var task = await context.ToDoTasks.FindAsync(id);
            if (task == null)
                return null;


            task.Title = taskRequest.Title;
            task.Description = taskRequest.Description;
            task.IsCompleted = taskRequest.IsCompleted;

            await context.SaveChangesAsync();

            return task;
        }

        // Marks a task as completed by its id.
        public async Task<bool> MarkTaskAsCompletedAsync(int id)
        {
            var task = await context.ToDoTasks.FindAsync(id);
            if (task is null)
                return false;

            task.IsCompleted = !task.IsCompleted;

            await context.SaveChangesAsync();
            return true;
        }

        // Deletes a task by its id.
        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await context.ToDoTasks.FindAsync(id);
            if (task is null)
                return false;

            context.ToDoTasks.Remove(task);
            await context.SaveChangesAsync();
            return true;
        }
    }
}