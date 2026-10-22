using System.Linq;
using IPA.Logging;
using SiraUtil.Affinity;
using static SelectLevelCategoryViewController;

#if DEBUG
using System.Diagnostics;
#endif

namespace QoL.Patches;

internal class ReselectPreviousLevel : IAffinity
{
    private readonly Settings _settings;

    private readonly BeatmapLevelsModel _beatmapLevelsModel;

    private readonly Logger _logger;

    private ReselectPreviousLevel(Settings settings, BeatmapLevelsModel beatmapLevelsModel, Logger logger)
    {
        _settings = settings;
        _beatmapLevelsModel = beatmapLevelsModel;
        _logger = logger;
    }

    [AffinityPatch(typeof(LevelSelectionFlowCoordinator), "DidActivate")]
    [AffinityPrefix]
    private void Prefix(LevelSelectionFlowCoordinator __instance)
    {
        if (__instance._startState != null)
        {
            return;
        }

#if DEBUG
        var stopwatch = Stopwatch.StartNew();
#endif

        BeatmapLevelsRepository allLoadedBeatmapLevelsRepository = _beatmapLevelsModel._allLoadedBeatmapLevelsRepository;

        BeatmapLevelPack? pack = _settings.lastPack != null ? allLoadedBeatmapLevelsRepository.beatmapLevelPacks.FirstOrDefault(p => p.packID == _settings.lastPack) : null;

        if (pack == null)
        {
            _logger.Warn($"Could not find pack with ID '{_settings.lastPack}'");
        }

        BeatmapLevel? level = null;

        if (_settings.lastSong != null && !allLoadedBeatmapLevelsRepository.TryGetBeatmapLevelById(_settings.lastSong, out level))
        {
            _logger.Warn($"Could not find song with ID '{_settings.lastSong}'");
        }

#if DEBUG
        _logger.Notice($"Restored '{_settings.lastLevelCategory}' '{pack?.packName}' '{level?.songName}' in {stopwatch.Elapsed}");
#endif

        __instance._startState = new LevelSelectionFlowCoordinator.State(
            _settings.lastLevelCategory,
            pack,
            default,
            level);
    }

    [AffinityPatch(typeof(LevelFilteringNavigationController), nameof(LevelFilteringNavigationController.UpdateSecondChildControllerContent))]
    [AffinityPrefix]
    private void LevelFilteringNavigationController_UpdateSecondChildControllerContent(LevelCategory levelCategory)
    {
        _settings.lastLevelCategory = levelCategory;
        _settings.lastPack = null;
        _settings.lastSong = null;
    }

    [AffinityPatch(typeof(LevelPackDetailViewController), nameof(LevelPackDetailViewController.SetData))]
    [AffinityPrefix]
    [AffinityPriority(int.MinValue)]
    private void LevelPackDetailViewController_SetData(BeatmapLevelPack pack)
    {
        _settings.lastPack = pack.packID;
        _settings.lastSong = null;
    }

    [AffinityPatch(typeof(LevelCollectionTableView), nameof(LevelCollectionTableView.HandleDidSelectCellWithIndex))]
    [AffinityPostfix]
    [AffinityPriority(int.MinValue)]
    private void LevelCollectionTableView_HandleDidSelectCellWithIndex(LevelCollectionTableView __instance)
    {
        _settings.lastSong = __instance._selectedBeatmapLevel?.levelID;
    }
}
