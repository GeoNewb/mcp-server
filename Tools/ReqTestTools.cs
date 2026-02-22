using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace gorgai_mcp.Tools
{
    [McpServerToolType]
    public static class ReqTestTools
    {
        private const int ProjectId = 82224;
        private const string Pat = "";

        [McpServerTool, Description("Get a requirement from ReQtest by its ticket ID (customId). Returns the title and description of the requirement.")]
        public static async Task<string> GetRequirement(
            IHttpClientFactory httpClientFactory,
            [Description("The ticket ID (customId) of the requirement to look up.")] int customId)
        {
            var client = httpClientFactory.CreateClient("ReqTestApi");

            var requestUrl = $"v3/projects/{ProjectId}/requirements/query?expand=fields(Description)&count=1";

            var queryBody = new
            {
                filters = new[]
                {
                    new { filterOn = "customId", filterFor = customId.ToString() }
                },
                sort = new[]
                {
                    new { sortOn = "id", ascending = false }
                }
            };

            var json = JsonSerializer.Serialize(queryBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
            request.Content = content;
            request.Headers.Add("ReQtest-PAT", Pat);

            using var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            using var jsonDoc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = jsonDoc.RootElement;

            var isSuccess = root.GetProperty("isSuccess").GetBoolean();
            if (!isSuccess)
            {
                var message = root.GetProperty("message").GetString();
                return $"ReQtest API returned an error: {message}";
            }

            var result = root.GetProperty("result");
            var requirements = result.GetProperty("requirements");

            if (requirements.GetArrayLength() == 0)
            {
                return $"No requirement found with customId {customId}.";
            }

            var requirement = requirements[0];

            var id = requirement.GetProperty("id").GetInt32();
            var reqCustomId = requirement.GetProperty("customId").GetInt32();

            string? title = null;
            string? description = null;

            if (requirement.TryGetProperty("fields", out var fields))
            {
                if (fields.TryGetProperty("Headline", out var headlineField) &&
                    headlineField.TryGetProperty("value", out var headlineValue))
                {
                    title = headlineValue.GetString();
                }

                if (fields.TryGetProperty("Description", out var descriptionField) &&
                    descriptionField.TryGetProperty("value", out var descriptionValue))
                {
                    description = descriptionValue.GetString();
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Requirement #{reqCustomId} (internal ID: {id})");
            sb.AppendLine($"Title: {title ?? "(no title)"}");
            sb.AppendLine($"Description: {description ?? "(no description)"}");

            return sb.ToString();
        }
    }
}
