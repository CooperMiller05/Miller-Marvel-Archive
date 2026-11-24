
using MarvelArchive.Models;
using System.Globalization;
using System.Text.Json;

namespace MarvelArchive.Services
{
    public class ComicApiService
    {
        private readonly HttpClient _httpClient;

        public ComicApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(List<ComicSeries> Items, bool HasNext, int Total)>
            GetComicSeriesPageAsync(int offset, int limit)
        {
            var response = await _httpClient.GetAsync(
                $"series?limit={limit}&offset={offset}");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            var root = document.RootElement;
            var items = root.GetProperty("items");

            var seriesList = new List<ComicSeries>();

            foreach (var item in items.EnumerateArray())
            {
                int seriesId = GetInt(item, "id");
                string title = GetString(item, "name");

                if (seriesId == 0 || string.IsNullOrWhiteSpace(title))
                    continue;

                seriesList.Add(new ComicSeries
                {
                    SeriesId = seriesId,
                    Title = title
                });
            }

            bool hasNext = root.GetProperty("has_next").GetBoolean();
            int total = GetInt(root, "total");

            await Task.Delay(1100);

            return (seriesList, hasNext, total);
        }

        public async Task<(List<ComicIssue> Items, bool HasNext, int Total)>
            GetComicIssuesPageAsync(int offset, int limit)
        {
            var response = await _httpClient.GetAsync(
                $"issues?limit={limit}&offset={offset}");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            var root = document.RootElement;
            var items = root.GetProperty("items");

            var issueList = new List<ComicIssue>();

            foreach (var item in items.EnumerateArray())
            {
                int issueId = GetInt(item, "id");

                if (issueId == 0)
                    continue;

                issueList.Add(new ComicIssue
                {
                    IssueId = issueId,
                    SeriesId = GetNullableInt(item, "seriesId"),
                    Title = GetString(item, "title"),
                    IssueNumber = GetNullableInt(item, "issueNumber"),
                    ReleaseDate = GetReleaseDate(item)
                });
            }

            bool hasNext = root.GetProperty("has_next").GetBoolean();
            int total = GetInt(root, "total");

            await Task.Delay(1100);

            return (issueList, hasNext, total);
        }

        private static string GetString(JsonElement element, string name)
        {
            if (element.TryGetProperty(name, out var value))
                return value.ToString();

            return string.Empty;
        }

        private static int GetInt(JsonElement element, string name)
        {
            return int.TryParse(
                GetString(element, name),
                out int result) ? result : 0;
        }

        private static int? GetNullableInt(JsonElement element, string name)
        {
            return int.TryParse(
                GetString(element, name),
                out int result) ? result : null;
        }

        private static DateOnly? GetReleaseDate(JsonElement item)
        {
            string dateValue = GetString(item, "onSaleDate");

            if (DateTimeOffset.TryParse(
                dateValue,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
            {
                return DateOnly.FromDateTime(date.Date);
            }

            return null;
        }
    }
}
