using JiraAIAgent.Models;
using JiraAIAgent.Services;
using Microsoft.AspNetCore.Mvc;

namespace JiraAIAgent.Controllers
{
    [ApiController]
    [Route("jira-webhook")]
    public class JiraController : ControllerBase
    {
        private readonly JiraService _jiraService;

        public JiraController(JiraService jiraService)
        {
            _jiraService = jiraService;
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveWebhook([FromBody] JiraWebhookRequest request)
        {
            await _jiraService.ProcessIssue(request);
            return Ok(new { message = "Processed successfully" });
        }
    }
}