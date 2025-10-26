using Microsoft.AspNetCore.Mvc;

namespace SmartScheduler.Scheduling
{
    [ApiController]
    [Route("api/v1/projects")]
    public class SchedulingController : ControllerBase
    {
        private readonly ISchedulingService _schedulingService;

        public SchedulingController(ISchedulingService schedulingService)
        {
            _schedulingService = schedulingService;
        }

        [HttpPost("{projectId}/schedule")]
        public IActionResult GenerateSchedule(string projectId, [FromBody] ScheduleRequest request)
        {
            // You could use projectId here to fetch project-specific data if needed
            // For now, it's just part of the route as per the assignment

            if (request.Tasks == null || !request.Tasks.Any())
            {
                return BadRequest(new ScheduleErrorResponse("Task list cannot be empty."));
            }

            try
            {
                var recommendedOrder = _schedulingService.GenerateSchedule(request.Tasks);
                var response = new ScheduleResponse(recommendedOrder);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                // This catches the cyclic dependency error
                return BadRequest(new ScheduleErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                // Catch any other unexpected errors
                return StatusCode(500, new ScheduleErrorResponse($"An internal server error occurred: {ex.Message}"));
            }
        }
    }
}