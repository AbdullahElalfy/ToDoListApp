namespace ToDoListApp.Contracts.Tasks.Requests
{
    public record UpdateTaskRequest
    (
        string Title,
        string Description,
        bool IsCompleted
    );
}

