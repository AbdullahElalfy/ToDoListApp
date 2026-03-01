namespace ToDoListApp.Contracts.Requests
{
    public record CreateTaskRequest
    (
        string Title,
        string Description,
        bool IsCompleted
    );
}