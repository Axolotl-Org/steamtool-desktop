namespace OpenSteamTool.Injector.Services;

/// <summary>
/// Lua 脚本管理服务
/// </summary>
public static class LuaManager
{
    /// <summary>
    /// Lua 脚本在 Steam 中的目标目录
    /// </summary>
    public static string GetLuaDirectory(string steamPath) =>
        Path.Combine(steamPath, "config", "stplug-in");

    /// <summary>
    /// 确保 Lua 目录存在
    /// </summary>
    public static string EnsureLuaDirectory(string steamPath)
    {
        var luaDir = GetLuaDirectory(steamPath);
        Directory.CreateDirectory(luaDir);
        return luaDir;
    }

    /// <summary>
    /// 确保指定的 Lua 目录存在（接受绝对路径）
    /// </summary>
    public static string EnsureLuaDirectoryByPath(string luaDir)
    {
        Directory.CreateDirectory(luaDir);
        return luaDir;
    }

    /// <summary>
    /// 获取 Steam Lua 目录中所有 Lua 脚本
    /// </summary>
    public static List<LuaScriptInfo> GetInstalledScripts(string steamPath)
    {
        var luaDir = GetLuaDirectory(steamPath);
        if (!Directory.Exists(luaDir))
            return [];

        return Directory.GetFiles(luaDir, "*.lua")
            .Select(f => new LuaScriptInfo(
                FileName: Path.GetFileName(f),
                FullPath: f,
                SizeBytes: new FileInfo(f).Length,
                LastModified: File.GetLastWriteTime(f)
            ))
            .OrderBy(s => s.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 从本地目录导入 Lua 脚本
    /// </summary>
    public static List<(string FileName, bool Success, string? Error)> ImportScripts(
        IEnumerable<string> sourceFiles, string steamPath, bool overwrite = true)
    {
        var results = new List<(string, bool, string?)>();
        var targetDir = EnsureLuaDirectory(steamPath);

        foreach (var sourceFile in sourceFiles)
        {
            var fileName = Path.GetFileName(sourceFile);
            var targetFile = Path.Combine(targetDir, fileName);

            try
            {
                if (File.Exists(targetFile) && !overwrite)
                {
                    results.Add((fileName, false, "已存在且未启用覆盖"));
                    continue;
                }

                File.Copy(sourceFile, targetFile, overwrite);
                results.Add((fileName, true, null));
            }
            catch (Exception ex)
            {
                results.Add((fileName, false, ex.Message));
            }
        }

        return results;
    }

    /// <summary>
    /// 从本地目录导入 Lua 脚本到指定绝对路径目录
    /// </summary>
    public static List<(string FileName, bool Success, string? Error)> ImportScriptsTo(
        IEnumerable<string> sourceFiles, string luaDir, bool overwrite = true)
    {
        EnsureLuaDirectoryByPath(luaDir);
        var results = new List<(string, bool, string?)>();

        foreach (var sourceFile in sourceFiles)
        {
            var fileName = Path.GetFileName(sourceFile);
            var targetFile = Path.Combine(luaDir, fileName);

            try
            {
                if (File.Exists(targetFile) && !overwrite)
                {
                    results.Add((fileName, false, "已存在且未启用覆盖"));
                    continue;
                }

                File.Copy(sourceFile, targetFile, overwrite);
                results.Add((fileName, true, null));
            }
            catch (Exception ex)
            {
                results.Add((fileName, false, ex.Message));
            }
        }

        return results;
    }

    /// <summary>
    /// 删除指定的 Lua 脚本
    /// </summary>
    public static bool DeleteScript(string steamPath, string fileName)
    {
        var targetFile = Path.Combine(GetLuaDirectory(steamPath), fileName);
        if (!File.Exists(targetFile))
            return false;

        try
        {
            File.Delete(targetFile);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 创建示例 Lua 脚本内容（仅 AppId + 可选密钥 + token，降级方案）
    /// </summary>
    public static string GenerateSampleScript(int appId, string? depotKey = null, string? token = null)
    {
        var lines = new List<string>();

        if (!string.IsNullOrEmpty(depotKey))
            lines.Add($"addappid({appId}, 0, \"{depotKey}\")");
        else
            lines.Add($"addappid({appId})");

        if (!string.IsNullOrEmpty(token))
            lines.Add($"addtoken({appId}, \"{token}\")");

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>
    /// 允许的 SteamTools Lua API 函数名（白名单）
    /// </summary>
    private static readonly HashSet<string> AllowedFunctions = new(StringComparer.Ordinal)
    {
        "addappid",
        "addtoken",
        "setManifestid"
    };

    /// <summary>
    /// Lua 脚本中禁止出现的危险关键字/模式（黑名单）
    /// 这些通常意味着脚本有恶意行为或不是合法的 SteamTools 配置脚本
    /// </summary>
    private static readonly string[] DangerousPatterns =
    [
        "\\brequire\\s*\\(",
        "\\bdofile\\s*\\(",
        "\\bloadfile\\s*\\(",
        "\\bloadstring\\s*\\(",
        "\\bload\\s*\\(",
        "\\bgetfenv\\b",
        "\\bsetfenv\\b",
        "\\bgetmetatable\\b\\s*\\(",
        "\\bsetmetatable\\b\\s*\\(",
        "\\bos\\.[A-Za-z_]+\\s*\\(",
        "\\bio\\.[A-Za-z_]+\\s*\\(",
        "\\bdebug\\.[A-Za-z_]+\\s*\\(",
        "\\bcoroutine\\.[A-Za-z_]+\\s*\\(",
        "\\bstring\\.dump\\b",
        "\\b__import|loadlib",
    ];

    /// <summary>
    /// 预编译的危险模式正则（静态初始化一次）
    /// </summary>
    private static readonly System.Text.RegularExpressions.Regex[] PrecompiledDangerousRegexes =
        DangerousPatterns.Select(p =>
            new System.Text.RegularExpressions.Regex(p,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Compiled)).ToArray();

    /// <summary>
    /// 预编译的函数调用正则（白名单校验用）
    /// </summary>
    private static readonly System.Text.RegularExpressions.Regex FuncCallRegex = new(
        @"([a-zA-Z_][a-zA-Z0-9_]*)\s*\(",
        System.Text.RegularExpressions.RegexOptions.None |
        System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>
    /// 验证 Lua 脚本是否只包含预期的 SteamTools 函数调用
    /// </summary>
    /// <param name="luaContent">原始 Lua 脚本内容</param>
    /// <returns>验证结果（含危险行列表）</returns>
    public static LuaValidationResult ValidateScript(string luaContent)
    {
        var issues = new List<string>();

        var lines = luaContent.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        int lineNum = 0;

        foreach (var rawLine in lines)
        {
            lineNum++;
            var line = rawLine.Trim();
            if (line.Length == 0) continue;

            // 跳过注释行
            if (line.StartsWith("--")) continue;

            // 检测危险模式（使用预编译的正则数组）
            foreach (var regex in PrecompiledDangerousRegexes)
            {
                if (regex.IsMatch(line))
                {
                    issues.Add($"Line {lineNum}: {line}");
                    break;
                }
            }

            // 检测非白名单函数调用（使用预编译正则）
            foreach (System.Text.RegularExpressions.Match match in FuncCallRegex.Matches(line))
            {
                var funcName = match.Groups[1].Value;
                if (!AllowedFunctions.Contains(funcName))
                {
                    // 忽略标准 Lua 操作符类 token（nil, true, false, not 等后面不跟括号）
                    if (funcName is "nil" or "true" or "false" or "not" or "and" or "or" or "if"
                        or "then" or "else" or "elseif" or "end" or "while" or "do" or "for"
                        or "in" or "repeat" or "until" or "return" or "break" or "function"
                        or "local" or "var" or "goto")
                        continue;

                    issues.Add($"Line {lineNum}: unknown function '{funcName}' call — {line}");
                }
            }
        }

        return new LuaValidationResult(issues.Count == 0, issues);
    }

    /// <summary>
    /// 将 Lua 脚本中的 LF 换行统一转换为 CRLF（Windows 风格）
    /// </summary>
    public static string NormalizeLineEndings(string content)
    {
        if (string.IsNullOrEmpty(content)) return content;

        // 先统一 \r\n 和 \r 为 \n，再批量替换为 \r\n
        var normalized = content
            .Replace("\r\n", "\n")
            .Replace("\r", "\n");

        return normalized.Replace("\n", "\r\n");
    }

    /// <summary>
    /// 解析 Lua 脚本中的 AppId 配置
    /// </summary>
    public static List<(int AppId, string RawLine)> ParseScriptAppIds(string luaContent)
    {
        var results = new List<(int, string)>();

        // 匹配 addappid(数字) 或 addappid(数字, ...)
        var matches = System.Text.RegularExpressions.Regex.Matches(
            luaContent,
            @"addappid\s*\(\s*(\d+)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        foreach (System.Text.RegularExpressions.Match match in matches)
        {
            if (int.TryParse(match.Groups[1].Value, out var appId))
            {
                // 找到完整行
                var lineStart = luaContent.LastIndexOf('\n', match.Index);
                if (lineStart < 0) lineStart = 0; else lineStart++;
                var lineEnd = luaContent.IndexOf('\n', match.Index);
                if (lineEnd < 0) lineEnd = luaContent.Length;
                var rawLine = luaContent[lineStart..lineEnd].Trim();

                results.Add((appId, rawLine));
            }
        }

        return results;
    }
}

/// <summary>
/// Lua 脚本信息
/// </summary>
public record LuaScriptInfo(
    string FileName,
    string FullPath,
    long SizeBytes,
    DateTime LastModified)
{
    public string SizeDisplay => SizeBytes >= 1024
        ? $"{SizeBytes / 1024.0:F1} KB"
        : $"{SizeBytes} B";
}

/// <summary>
/// Lua 脚本验证结果
/// </summary>
public record LuaValidationResult(
    bool IsValid,
    List<string> Issues);
