namespace ToDoListApp.Contracts.Requests
{
    public record UpdateTaskRequest
    (
        string Title,
        string Description,
        bool IsCompleted
    );
}

