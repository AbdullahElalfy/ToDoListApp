using ToDoListApp.Contracts.Tasks.Requests;
using ToDoListApp.Entites;

namespace ToDoListApp.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<ToDoTask>> GetAllTasksAsync();
        Task<ToDoTask> GetTaskByIdAsync(int id);
        Task<ToDoTask> CreateTaskAsync(CreateTaskRequest taskRequest);
        Task<ToDoTask> UpdateTaskAsync(int id, UpdateTaskRequest taskRequest);
        Task<bool> MarkTaskAsCompletedAsync(int id);
        Task<bool> DeleteTaskAsync(int id);

    }
}
