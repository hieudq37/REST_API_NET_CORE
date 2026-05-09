using Learn_.Net.DTOs;
using Learn_.Net.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;


namespace Learn_.Net.ControllersAPI
{
    [ApiController]

    [Authorize]

    [Route("api/tasks")]

    public class TaskAPIController : ControllerBase
    {
        private readonly ITaskService _service;

        private readonly IExportServices _serviceExport;

        private readonly ILogger _logger;

        public TaskAPIController(ITaskService service, ILogger<TaskAPIController> logger, IExportServices serviceExport)
        {
            _logger = logger;

            _service = service;

            _serviceExport = serviceExport;
        }


        //get all tasks
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var tasks = await _service.GetAllAsync(userId, pageNumber, pageSize);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try {
                var task = await _service.GetByIdAsync(id);
                if (task == null)
                    return NotFound(new { message = "Task không tồn tại" });
                return Ok(task);
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //create task
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDTO dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                await _service.CreateAsync(dto, userId);

                _logger.LogInformation("UserID {UserId} created task {Title}", userId, dto.Title);

                return StatusCode(201, new { message = "Tạo thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //edit task
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDTO dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _service.UpdateAsync(id, dto);
                return Ok(new { message = "Cập nhật thành công" });
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //delete task
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(new { message = "Xóa thành công" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/quick-update")]
        public async Task<IActionResult> QuickUpdate(int id,[FromBody] QuickUpdateTaskDTO dto)
        {
            
            try
            {
                await _service.QuickUpdateAsync(id, dto);
                return Ok(new { message = "Cập nhật thành công" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("export-excel")]
        [Authorize]
        public async Task<IActionResult> ExportExcel()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var fileBytes = await _serviceExport.ExportTask(userId);

            var fileName = $"tasks-report-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

    }

}
