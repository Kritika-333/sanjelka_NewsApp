using System.Net.Http.Json;
using NewsApp.Models;

namespace NewsApp.Services;

public class GNewsService
{
    string apiKey =
"1baf9ce0bc86a7b30ce8f62abcc4e86e";

    public async Task<List<NewsArticle>>
    GetNews(string category)
    {
        string url =
$"https://gnews.io/api/v4/top-headlines?category={category.ToLower()}&lang=en&apikey={apiKey}";

        HttpClient client =
new();

        var response =
await client
.GetFromJsonAsync
<NewsResponse>(url);

        return
response?.Articles
?? new();
    }
}