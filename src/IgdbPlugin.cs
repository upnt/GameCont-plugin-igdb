using System.Windows;
using GameCont.Models;
using GameCont.Plugins;

namespace GameCont.Plugin.Igdb;

public sealed class IgdbPlugin : IMetadataProvider, IPluginSettings
{
    IgdbTagService? _service = IgdbTagService.FromStoredCredentials();
    bool _refetchAll;

    public string Name => "IGDB";

    public bool IsConfigured => _service != null;

    public async Task<int> FetchAsync(IReadOnlyList<Game> games, IProgress<string> progress, CancellationToken ct = default)
    {
        if (_service is not { } service) return 0;
        if (_refetchAll)
        {
            // 手動で選んだ照合は残し、それ以外を取り直す
            foreach (var game in games)
            {
                if (game.Igdb is { IsManualMatch: true, GameId: { } id })
                    game.Igdb = await service.FetchByIdAsync(id, manualMatch: true, ct) ?? game.Igdb;
                else
                    game.Igdb = null;
            }
            _refetchAll = false;
        }
        return await service.FetchMissingAsync(games, progress, ct);
    }

    public IgdbInfo? ChooseMatch(Window owner, string gameName)
    {
        if (_service == null) return null;
        var dialog = new IgdbMatchWindow(_service, gameName) { Owner = owner };
        return dialog.ShowDialog() == true ? dialog.Result : null;
    }

    public void ShowSettings(Window owner)
    {
        var dialog = new IgdbSettingsWindow { Owner = owner };
        dialog.ShowDialog();
        _service = IgdbTagService.FromStoredCredentials();
        if (dialog.RefetchRequested) _refetchAll = true;
    }
}
