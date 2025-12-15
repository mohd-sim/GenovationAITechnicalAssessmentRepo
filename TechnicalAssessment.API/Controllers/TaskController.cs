using Microsoft.AspNetCore.Mvc;
using TechnicalAssessment.Application.Interfaces;
using TechnicalAssessment.Application.Services.Interfaces;
using TechnicalAssessment.Domain.Entities;
using TechnicalAssessment.Domain.Enums;

namespace TechnicalAssessment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController(ITasksService tasksService) : ControllerBase
    {

        /// <summary>
        /// Create a new task (Admin only)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] Tasks task)
        {
            var role = HttpContext.Items["CurrentUserRole"]?.ToString();

            if (role != Role.Admin.ToString())
                return Forbid("Only admin can create tasks");

            var createdTask = await tasksService.InsertAsync(task);
            return Ok(createdTask);
        }

        /// <summary>
        /// Get a task by Id (Admin/User)
        /// </summary>
        /// <param name="id">Task Id</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var role = HttpContext.Items["CurrentUserRole"]?.ToString();
            var currentUserId = (int)HttpContext.Items["CurrentUserId"];

            var task = await tasksService.GetByIdAsync(id);
            if (task == null) return NotFound();

            if (role != Role.Admin.ToString() && task.UserId != currentUserId)
                return Forbid("You can only view your own tasks");

            return Ok(task);
        }

        /// <summary>
        /// Get all tasks (Admin only)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var role = HttpContext.Items["CurrentUserRole"]?.ToString();
            if (role != Role.Admin.ToString())
                return Forbid("Only Admin can view all tasks");

            var tasks = await tasksService.GetAllAsync();
            return Ok(tasks);
        }

        /// <summary>
        /// Update a task (Admin can update all, User can update status only)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] Tasks updatedTask)
        {
            var role = HttpContext.Items["CurrentUserRole"]?.ToString();
            var currentUserId = (int)HttpContext.Items["CurrentUserId"];

            var existingTask = await tasksService.GetByIdAsync(id);
            if (existingTask == null) return NotFound();

            if (role == Role.User.ToString() && existingTask.UserId != currentUserId)
                return Forbid("You can only update your own tasks");

            if (role == Role.User.ToString())
            {
                existingTask.Status = updatedTask.Status;
            }
            else if (role == Role.Admin.ToString())
            {
                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.UserId = updatedTask.UserId;
                existingTask.Status = updatedTask.Status;
            }

            await tasksService.UpdateAsync(existingTask);
            return Ok(existingTask);
        }

        /// <summary>
        /// Delete a task (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var role = HttpContext.Items["CurrentUserRole"]?.ToString();
            if (role != Role.Admin.ToString())
                return Forbid("Only Admin can delete tasks");

            await tasksService.DeleteAsync(id);
            return NoContent();
        }
    }
}
