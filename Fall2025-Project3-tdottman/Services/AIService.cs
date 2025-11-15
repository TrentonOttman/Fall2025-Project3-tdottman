using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace Fall2025_Project3_tdottman.Services
{
    public interface IAIService
    {
        Task<List<string>> GenerateMovieReviewsAsync(string movieTitle);
        Task<List<string>> GenerateActorTweetsAsync(string actorName);
    }

    public class AIService : IAIService
    {
        private readonly AzureOpenAIClient _client;
        private readonly string _deploymentName;

        public AIService(IConfiguration configuration)
        {
            var endpoint = configuration["AzureOpenAI:Endpoint"];
            var apiKey = configuration["AzureOpenAI:ApiKey"];
            _deploymentName = configuration["AzureOpenAI:DeploymentName"];

            _client = new AzureOpenAIClient(
                new Uri(endpoint),
                new AzureKeyCredential(apiKey)
            );
        }

        public async Task<List<string>> GenerateMovieReviewsAsync(string movieTitle)
        {
            var chatClient = _client.GetChatClient(_deploymentName);

            var prompt = $@"Generate exactly 10 movie reviews for '{movieTitle}'. 
                            Make them varied in tone (some positive, some negative, some mixed) and length.
                            Return ONLY a JSON array of strings with no additional text or formatting.
                            Example format: [""review1"", ""review2"", ""review3""]";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a movie critic who generates diverse, realistic movie reviews in JSON format. Be harsh, but also accurate."),
                new UserChatMessage(prompt)
            };

            var response = await chatClient.CompleteChatAsync(messages);

            var content = response.Value.Content[0].Text;

            // Parse JSON response
            var reviews = System.Text.Json.JsonSerializer.Deserialize<List<string>>(content);

            return reviews ?? new List<string>();
        }

        public async Task<List<string>> GenerateActorTweetsAsync(string actorName)
        {
            var chatClient = _client.GetChatClient(_deploymentName);

            var prompt = $@"Generate exactly 20 tweets about the actor '{actorName}'. 
                            Make them varied in tone (some positive, some negative, some mixed) and realistic like actual Twitter posts.
                            Return ONLY a JSON array of strings with no additional text or formatting.
                            Example format: [""tweet1"", ""tweet2"", ""tweet3""]";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a social media content generator who creates realistic tweets in JSON format."),
                new UserChatMessage(prompt)
            };

            var response = await chatClient.CompleteChatAsync(messages);

            var content = response.Value.Content[0].Text;

            // Parse JSON response
            var tweets = System.Text.Json.JsonSerializer.Deserialize<List<string>>(content);

            return tweets ?? new List<string>();
        }
    }
}