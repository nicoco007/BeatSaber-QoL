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
    internal static Settings settings = null!;
    internal static Logger log = null!;

    private readonly Harmony _harmony = new("com.nicoco007.qol");

    /// <inheritdoc/>
    [Init]
    public Plugin(Config config, Logger logger, Zenjector zenjector)
    {
        settings = config.Generated<Settings>();
        log = logger;

        zenjector.UseLogger(logger);

        zenjector.Install(Location.App, container =>
        {
            container.Bind<Settings>().FromInstance(settings);
            container.Bind<IAffinity>().To<ReselectPreviousLevel>().AsSingle().NonLazy();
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
        log.Info($"{nameof(QoL)} enabled.");
        _harmony.PatchAll();
    }

    /// <inheritdoc/>
    [OnDisable]
    public void OnDisable()
    {
        _harmony.UnpatchSelf();
        log.Info($"{nameof(QoL)} disabled.");
    }
}
