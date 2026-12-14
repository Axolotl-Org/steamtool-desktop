using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace OpenSteamTool.Injector.Services;

/// <summary>
/// SteamTools.games 公共 API 客户端
/// 文档: https://steamtools.games/developers
/// </summary>
public static class SteamToolsApi
{
    private const string BaseUrl = "https://steamtools.games";

    /// <summary>
    /// 浏览器风格 User-Agent，避免被 CDN 拦截
    /// </summary>
    private const string UserAgent =
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
        "(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";

    private static readonly HttpClient Client;

    static SteamToolsApi()
    {
        Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        Client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        Client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    /// <summary>
    /// 搜索 Steam 游戏（最多返回 10 条结果）
    /// </summary>
    public static async Task<SearchResult> SearchAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Query cannot be empty", nameof(query));

        var url = $"{BaseUrl}/api/search?query={Uri.EscapeDataString(query)}";
        using var resp = await Client.GetAsync(url, ct).ConfigureAwait(false);

        var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        if (!resp.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Search failed ({(int)resp.StatusCode}): {body}", null, resp.StatusCode);
        }

        var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        if (root.TryGetProperty("code", out var codeEl) && codeEl.GetInt32() != 0)
        {
            var msg = root.TryGetProperty("message", out var msgEl) ? msgEl.GetString() : "unknown error";
            throw new InvalidOperationException($"SteamTools API error: {msg}");
        }

        var results = new List<SearchGameItem>();
        if (root.TryGetProperty("data", out var dataEl) &&
            dataEl.TryGetProperty("results", out var resultsEl))
        {
            foreach (var item in resultsEl.EnumerateArray())
            {
                results.Add(new SearchGameItem(
                    Id: item.TryGetProperty("id", out var idEl) ? idEl.GetString() ?? "" : "",
                    Name: item.TryGetProperty("name", out var nameEl) ? nameEl.GetString() ?? "" : "",
                    Image: item.TryGetProperty("image", out var imgEl) ? imgEl.GetString() : null
                ));
            }
        }

        return new SearchResult(results);
    }

    /// <summary>
    /// 为指定 AppId 生成 Lua+manifest URL 对
    /// </summary>
    public static async Task<GenerateResult> GenerateAsync(string appId, string branch = "public", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(appId))
            throw new ArgumentException("AppId cannot be empty", nameof(appId));

        var payload = JsonSerializer.Serialize(new { appId, branch });
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var resp = await Client.PostAsync($"{BaseUrl}/api/generate", content, ct).ConfigureAwait(false);

        var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        if (!resp.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Generate failed ({(int)resp.StatusCode}): {body}", null, resp.StatusCode);
        }

        var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        if (root.TryGetProperty("code", out var codeEl) && codeEl.GetInt32() != 0)
        {
            var msg = root.TryGetProperty("message", out var msgEl) ? msgEl.GetString() : "unknown error";
            throw new InvalidOperationException($"SteamTools API error: {msg}");
        }

        if (!root.TryGetProperty("data", out var dataEl))
            throw new InvalidOperationException("Missing 'data' field in generate response");

        return new GenerateResult(
            AppId: GetString(dataEl, "appId"),
            Branch: GetString(dataEl, "branch"),
            GameName: GetString(dataEl, "gameName"),
            GameImage: GetStringOrNull(dataEl, "gameImage"),
            ManifestUrl: GetStringOrNull(dataEl, "manifestUrl"),
            LuaUrl: GetStringOrNull(dataEl, "luaUrl"),
            Instructions: dataEl.TryGetProperty("instructions", out var instrEl)
                ? instrEl.EnumerateArray().Select(x => x.GetString() ?? "").ToList()
                : []
        );
    }

    /// <summary>
    /// 下载 Lua 脚本原始内容
    /// </summary>
    public static async Task<string> DownloadLuaAsync(string luaUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(luaUrl))
            throw new ArgumentException("Lua URL cannot be empty", nameof(luaUrl));

        using var resp = await Client.GetAsync(luaUrl, ct).ConfigureAwait(false);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            throw new HttpRequestException(
                $"Lua download failed ({(int)resp.StatusCode}): {body}", null, resp.StatusCode);
        }

        return await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
    }

    private static string GetString(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) ? v.GetString() ?? "" : "";

    private static string? GetStringOrNull(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) ? v.GetString() : null;
}

// === 返回类型 ===

/// <summary>
/// 搜索结果
/// </summary>
public record SearchResult(List<SearchGameItem> Games);

/// <summary>
/// 单条搜索结果
/// </summary>
public record SearchGameItem(
    string Id,
    string Name,
    string? Image);

/// <summary>
/// Generate 接口返回的数据
/// </summary>
public record GenerateResult(
    string AppId,
    string Branch,
    string GameName,
    string? GameImage,
    string? ManifestUrl,
    string? LuaUrl,
    List<string> Instructions);
