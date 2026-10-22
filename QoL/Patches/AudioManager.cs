#if DEBUG
using IPA.Logging;
using SiraUtil.Affinity;

namespace QoL.Patches;

internal class LogMusicVolume : IAffinity
{
    private readonly Logger _logger;

    internal LogMusicVolume(Logger logger)
    {
        _logger = logger;
    }

    [AffinityPatch(typeof(AudioManager), nameof(AudioManager.musicVolume), AffinityMethodType.Setter)]
    [AffinityPrefix]
    public void Postfix(float value)
    {
        _logger.Info("Music volume set to: " + value);
    }
}
#endif // DEBUG
