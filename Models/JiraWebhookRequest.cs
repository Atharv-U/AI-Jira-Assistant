namespace JiraAIAgent.Models
{
    public class JiraWebhookRequest
    {
        public string? Key { get; set; }
        public string? Summary { get; set; }
        public string? Description { get; set; }
    }
}