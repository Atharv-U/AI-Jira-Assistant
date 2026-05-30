using JiraAIAgent.Models;
using OpenAI;
using OpenAI.Chat;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace JiraAIAgent.Services
{
    public class AiService
    {
        private readonly ChatClient _chatClient;

        public AiService(IConfiguration config)
        {
            var apiKey = config["OpenAI:ApiKey"];
            _chatClient = new ChatClient("gpt-4o-mini", apiKey);
        }

        public async Task<string> Analyze(string summary, string description)
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(
                    "You are a Jira AI assistant. You MUST return ONLY valid JSON. No extra text."
                ),

                new UserChatMessage(
                    $"Summary: {summary}\nDescription: {description}\n\n" +
                    "Return JSON in this EXACT format:\n" +
                    "{\"type\":\"bug|feature|task\",\"priority\":\"low|medium|high\",\"fix\":\"short suggestion\"}"
                )
            };

            var response = await _chatClient.CompleteChatAsync(messages);

            var text = string.Join(" ", response.Value.Content.Select(c => c.Text));

            Console.WriteLine("=== RAW AI OUTPUT ===");
            Console.WriteLine(text);

            // Extract JSON
            var start = text.IndexOf("{");
            var end = text.LastIndexOf("}");

            if (start == -1 || end == -1)
                throw new Exception("Invalid AI response");

            return text.Substring(start, end - start + 1);
        }

    }
}