using HarmonyLib;
using IPA;
using IPA.Config;
using IPA.Config.Stores;
using IPA.Logging;
using QoL.Patches;
using SiraUtil.Affinity;
using SiraUtil.Zenject;
using Zenject;

namespace QoL;

/// <inheritdoc/>
[Plugin(RuntimeOptions.DynamicInit)]
public class Plugin
{
    private readonly Harmony _harmony = new("com.nicoco007.qol");

    private readonly Logger _logger;

    /// <inheritdoc/>
    [Init]
    public Plugin(Config config, Logger logger, Zenjector zenjector)
    {
        _logger = logger;

        zenjector.UseLogger(logger);

        Settings settings = config.Generated<Settings>();

        zenjector.Install(Location.App, container =>
        {
            container.Bind<Settings>().FromInstance(settings);
            container.Bind<IAffinity>().To<ReselectPreviousLevel>().AsSingle().NonLazy();
            container.Bind<IAffinity>().To<SetLightIntensities>().AsSingle().NonLazy();

#if DEBUG
            container.Bind<IAffinity>().To<LogMusicVolume>().AsSingle().NonLazy();
#endif
        });

        zenjector.Install<GameplayCoreInstaller>(container =>
        {
            container.Bind(typeof(IInitializable)).To<AudioVolumeController>().AsSingle().NonLazy();
        });
    }

    /// <inheritdoc/>
    [OnEnable]
    public void OnEnable()
    {
        _logger.Info($"{nameof(QoL)} enabled.");
        _harmony.PatchAll();
    }

    /// <inheritdoc/>
    [OnDisable]
    public void OnDisable()
    {
        _harmony.UnpatchSelf();
        _logger.Info($"{nameof(QoL)} disabled.");
    }
}
