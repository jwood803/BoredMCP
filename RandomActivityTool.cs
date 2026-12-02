using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace BoredMCP
{
    [McpServerToolType]
    public class RandomActivityTool(IHttpClientFactory httpClientFactory)
    {
        [McpServerTool]
        [Description("Returns a random activity")]
        public async Task<Activity> GetRandomActivityAsync()
        {
            var client = httpClientFactory.CreateClient("bored");

            return await client.GetFromJsonAsync<Activity>("random");
        }

        [McpServerTool]
        [Description("Returns a random activity of a specified type and number of participants, if available")]
        public async Task<List<Activity>> GetActivitiesByFilter(string type, int? participants = null)
        {
            var client = httpClientFactory.CreateClient("bored");

            var escapedType = Uri.EscapeDataString(type);

            var apiString = $"filter?type={escapedType}";

            if (participants.HasValue)
            {
                apiString += $"&participants={participants.Value}";
            }

            return await client.GetFromJsonAsync<List<Activity>>(apiString);
        }
    }
}
