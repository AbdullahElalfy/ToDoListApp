namespace ToDoListApp.Contracts.Tasks.Requests
{
    public record CreateTaskRequest
    (
        string Title,
        string Description,
        bool IsCompleted
    );
}