using System;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Plant01.WCS.Cores.Helpers;

internal static class TimeGuard
{
    private static readonly HttpClient HttpClient = new HttpClient();
    private static readonly string[] Hosts = new[] { "https://www.baidu.com", "https://www.taobao.com", "https://www.aliyun.com" };
    private const string LocalFlagFile = "timeguard.flag";

    public static async Task<bool> CheckAsync()
    {
        // 1. 尝试获取网络时间
        var networkNow = await GetNetworkLocalNowAsync();
        if (networkNow.HasValue)
        {
            var now = networkNow.Value;
            var cutoff = new DateTime(now.Year, 4, 1);
            if (now.Date > cutoff.Date)
            {
                return false;
            }

            // 成功通过网络时间检查，记录本地指纹以防被回退
            try
            {
                var fingerprint = ComputeFingerprint(now);
                await File.WriteAllTextAsync(LocalFlagFile, fingerprint);
            }
            catch
            {
                // 忽略写入失败
            }

            return true;
        }

        // 2. 无网络时间，回退到本地指纹检查：
        try
        {
            if (!File.Exists(LocalFlagFile))
            {
                // 未有历史指纹且无法联网，拒绝运行
                return false;
            }

            var stored = await File.ReadAllTextAsync(LocalFlagFile);
            var localNow = DateTime.Now;
            var localFingerprint = ComputeFingerprint(localNow);

            // 如果本地时间回退导致指纹小于记录，则认为时间被篡改
            return string.Compare(localFingerprint, stored, StringComparison.Ordinal) >= 0;
        }
        catch
        {
            return false;
        }
    }

    private static async Task<DateTime?> GetNetworkLocalNowAsync()
    {
        foreach (var host in Hosts)
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                using var req = new HttpRequestMessage(HttpMethod.Head, host);
                var resp = await HttpClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                if (resp.Headers.Date.HasValue)
                {
                    return resp.Headers.Date.Value.UtcDateTime.ToLocalTime();
                }

                resp = await HttpClient.GetAsync(host, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                if (resp.Headers.Date.HasValue)
                {
                    return resp.Headers.Date.Value.UtcDateTime.ToLocalTime();
                }
            }
            catch
            {
                // ignore
            }
        }

        return null;
    }

    private static string ComputeFingerprint(DateTime dt)
    {
        // 使用日期与机器信息建立简单不可逆指纹
        var payload = $"{dt:yyyyMMddHHmmss}:{Environment.MachineName}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToBase64String(bytes);
    }
}
