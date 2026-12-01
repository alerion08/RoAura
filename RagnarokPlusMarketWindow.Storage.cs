using System.Text.Json;
using RoAura.Services;

namespace RoAura;

internal sealed partial class RagnarokPlusMarketWindow
{
    internal async Task<StorageAnalysis.Entry[]> ReadStorageAsync(CancellationToken cancellationToken, IProgress<string>? progress = null)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));
        var token = timeout.Token;
        var gateAcquired = false;
        var wasVisible = false;
        var needsLogin = false;
        var stage = "browser-queue";
        try
        {
            await _operation.WaitAsync(token);
            gateAcquired = true;
            wasVisible = IsVisible;
            stage = "browser-initialization";
            if (!IsVisible) ShowBackground();
            await InitializeAsync().WaitAsync(token);

            // Use a public same-origin page. The protected storage page can
            // cancel navigation before WebView2 exposes the sign-in redirect.
            stage = "public-page";
            var core = _browser.CoreWebView2;
            if (IsSignInPage(core.Source)) throw new RagnarokPlusSignInRequiredException();
            if (!IsStorageRequestOrigin(core.Source))
            {
                try { await NavigateAsync(new Uri(Home, "item-db"), token); }
                catch (Exception ex) when (ex is IOException or TimeoutException)
                {
                    DebugLog.Write($"RAGNAROK+ STORAGE: stage={stage}; login-fallback={ex.GetType().Name}");
                    core.Stop();
                    throw new RagnarokPlusSignInRequiredException();
                }
            }
            EnsureStorageRequestOrigin(core.Source);
            stage = "storage-api";
            const string start = """
                (() => {
                    if (location.origin !== 'https://ragnarok.plus') return false;
                    window.__roAuraStorage = null;
                    window.__roAuraStorageProgress = null;
                    fetch('/api/account/storage', {credentials: 'same-origin', cache: 'no-store', signal: AbortSignal.timeout(20000)}).then(async response => {
                        const finalUrl = new URL(response.url || location.href);
                        if (finalUrl.origin === location.origin && finalUrl.pathname.replace(/\/$/, '') === '/login') {
                            window.__roAuraStorage = {Status: 401};
                            return;
                        }
                        if (!response.ok) { window.__roAuraStorage = {Status: response.status}; return; }
                        window.__roAuraStorageProgress = {Done: 0, Total: 0};
                        const data = await response.json();
                        const keys = ['sc', 'sc2', 'sc3', 'hc', 'hc2', 'hc3'];
                        const meta = {};
                        const loaded = new Set();
                        for (const key of keys) {
                            if (!Array.isArray(data[key])) continue;
                            const rows = data[key];
                            const group = key.slice(0, 2).toUpperCase() + ' · ' + (key[2] || '1');
                            const ids = [...new Set(rows.map(row => Number(row.nameid))
                                .filter(id => Number.isSafeInteger(id) && id > 0 && !loaded.has(id)))];
                            window.__roAuraStorageProgress = {Group: group, Done: 0, Total: ids.length};
                            for (let index = 0; index < ids.length; index += 150) {
                                const chunk = ids.slice(index, index + 150);
                                try {
                                    const response = await fetch('/api/items/meta?ids=' + chunk.join(','), {credentials: 'same-origin'});
                                    if (response.ok) {
                                        Object.assign(meta, await response.json());
                                        for (const id of chunk) loaded.add(id);
                                    }
                                } catch { /* Local catalog fills absent metadata. */ }
                                window.__roAuraStorageProgress = {Group: group, Done: Math.min(index + 150, ids.length), Total: ids.length};
                            }
                        }
                        window.__roAuraStorage = {Status: response.status, Data: data, Meta: meta};
                    }).catch(() => { window.__roAuraStorage = {Status: 0}; });
                    return true;
                })()
                """;
            if (await core.ExecuteScriptAsync(start).WaitAsync(token) != "true")
            {
                DebugLog.Write($"RAGNAROK+ STORAGE: stage={stage}; login-fallback=script-not-started");
                throw new RagnarokPlusSignInRequiredException();
            }
            string? previousProgress = null;
            while (true)
            {
                token.ThrowIfCancellationRequested();
                EnsureStorageRequestOrigin(core.Source);
                var json = await core.ExecuteScriptAsync("window.__roAuraStorage ?? null").WaitAsync(token);
                if (json != "null")
                {
                    await core.ExecuteScriptAsync("delete window.__roAuraStorage").WaitAsync(token);
                    using var result = JsonDocument.Parse(json);
                    var status = result.RootElement.GetProperty("Status").GetInt32();
                    if (status is 0 or 401 or 403)
                    {
                        DebugLog.Write($"RAGNAROK+ STORAGE: stage={stage}; login-fallback-status={status}");
                        throw new RagnarokPlusSignInRequiredException();
                    }
                    if (status != 200) throw new InvalidDataException($"Ragnarok+ storage request: HTTP {status}.");
                    return StorageAnalysis.Parse(result.RootElement.GetProperty("Data"), result.RootElement.GetProperty("Meta"),
                        (mode, slot, type) => progress?.Report($"{mode} · {slot} · {type}"));
                }
                var current = await core.ExecuteScriptAsync("window.__roAuraStorageProgress ?? null").WaitAsync(token);
                if (current != "null" && current != previousProgress)
                {
                    stage = "storage-metadata";
                    previousProgress = current;
                    using var state = JsonDocument.Parse(current);
                    var group = state.RootElement.TryGetProperty("Group", out var storage) ? storage.GetString() : "Ragnarok+";
                    progress?.Report($"{group} · {state.RootElement.GetProperty("Done").GetInt32()}/{state.RootElement.GetProperty("Total").GetInt32()}");
                }
                await Task.Delay(200, token);
            }
        }
        catch (RagnarokPlusSignInRequiredException)
        {
            ShowSignInPage();
            needsLogin = true;
            throw;
        }
        catch (OperationCanceledException ex) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Ragnarok+ storage timed out at {stage}.", ex);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            DebugLog.Write($"RAGNAROK+ STORAGE: stage={stage}; error={ex.GetType().Name}");
            throw;
        }
        finally
        {
            if (gateAcquired)
            {
                try { if (!wasVisible && !needsLogin && IsVisible) Hide(); }
                finally { _operation.Release(); }
            }
        }
    }

    internal static bool IsStorageRequestOrigin(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var source) && IsRagnarokPlus(source);

    private static void EnsureStorageRequestOrigin(string? url)
    {
        if (IsSignInPage(url)) throw new RagnarokPlusSignInRequiredException();
        if (!IsStorageRequestOrigin(url)) throw new InvalidDataException("Unexpected Ragnarok+ page.");
    }

}
