using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoListApp.Contracts.Tasks.Requests;
using ToDoListApp.Services;


[Route("[controller]")]
[ApiController]
[Authorize]
public class TasksController(ITaskService taskService) : ControllerBase
{
    private readonly ITaskService taskService = taskService;

    // GET: api/tasks
    [HttpGet]
    public async Task<IActionResult> GetAllTasks()
    {
        var tasks = await taskService.GetAllTasksAsync();

        return Ok(new
        {
            message = "تم جلب المهام بنجاح.",
            data = tasks
        });
    }

    // GET: api/tasks/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await taskService.GetTaskByIdAsync(id);
        if (task == null)
        {
            return NotFound(new
            {
                message = "المهمة غير موجودة."
            });
        }
        return Ok(new
        {
            message = "تم جلب المهمة بنجاح.",
            data = task
        });
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<IActionResult> CreateTaskAsync([FromBody] CreateTaskRequest taskRequest)
    {

        var createdTask = await taskService.CreateTaskAsync(taskRequest);
        return CreatedAtAction(nameof(GetTaskById), new { id = createdTask.Id }, new
        {
            message = "تم إنشاء المهمة بنجاح.",
            data = createdTask
        });
    }

    // PUT: api/tasks/{id}
    [HttpPut("{id}")]

    public async Task<IActionResult> UpdateTaskAsync(int id, [FromBody] UpdateTaskRequest taskRequest)
    {
        var updatedTask = await taskService.UpdateTaskAsync(id, taskRequest);
        if (updatedTask == null)
        {
            return NotFound(new
            {
                message = "المهمة غير موجودة."
            });
        }
        return Ok(new
        {
            message = "تم تحديث المهمة بنجاح.",
            data = updatedTask
        });
    }
    // PATCH: api/tasks/{id}/complete
    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> MarkTaskAsCompletedAsync(int id)
    {
        var result = await taskService.MarkTaskAsCompletedAsync(id);

        if (!result)
        {
            return NotFound(new
            {
                message = "المهمة غير موجودة."
            });
        }

        return Ok(new
        {
            message = "تم وضع علامة إكمال على المهمة بنجاح."
        });
    }

    // DELETE: api/tasks/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTaskAsync(int id)
    {
        var result = await taskService.DeleteTaskAsync(id);
        if (!result)
        {
            return NotFound(new
            {
                message = "المهمة غير موجودة."
            });
        }
        return Ok(new
        {
            message = "تم حذف المهمة بنجاح."
        });
    }


}