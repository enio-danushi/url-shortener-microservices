using System.Net;

namespace Redirect.Api;

// The two fields Redirect needs from Links' GET /links/{code}. Links sends more;
// the JSON reader ignores fields that are not declared here.
public record LinkInfo(string Url, DateTimeOffset? DisabledAt);

// A typed client: the only class in Redirect that knows how to call Links.
public class LinksClient(HttpClient http)
{
    // Null when Links answers 404; an exception for anything else that is not a success.
    public async Task<LinkInfo?> FindAsync(string code, CancellationToken ct)
    {
        using var response = await http.GetAsync($"links/{Uri.EscapeDataString(code)}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<LinkInfo>(ct);
    }
}