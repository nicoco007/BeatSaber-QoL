using IPA.Logging;
using Zenject;

namespace QoL;

internal class AudioVolumeController : IInitializable
{
    private readonly GameplayCoreSceneSetupData _gameplayCoreSceneSetupData;

    private readonly PerceivedLoudnessPerLevelModel _perceivedLoudnessPerLevelModel;

    private readonly AudioManager _audioManager;

    private readonly Logger _logger;

    internal AudioVolumeController(GameplayCoreSceneSetupData gameplayCoreSceneSetupData, PerceivedLoudnessPerLevelModel perceivedLoudnessPerLevelModel, AudioManager audioManager, Logger logger)
    {
        _gameplayCoreSceneSetupData = gameplayCoreSceneSetupData;
        _perceivedLoudnessPerLevelModel = perceivedLoudnessPerLevelModel;
        _audioManager = audioManager;
        _logger = logger;
    }

    public void Initialize()
    {
        BeatmapLevel level = _gameplayCoreSceneSetupData.beatmapLevel;
        float volume = _perceivedLoudnessPerLevelModel.GetLoudnessCorrectionByLevelId(level.levelID);
        _logger.Notice($"Overriding volume: set to {volume}");
        _audioManager.musicVolume = volume;
    }
}
