using System.Runtime.CompilerServices;
using IPA.Config.Stores.Attributes;
using IPA.Config.Stores.Converters;

[assembly: InternalsVisibleTo(IPA.Config.Stores.GeneratedStore.AssemblyVisibilityTarget)]

namespace QoL;

internal class Settings
{
    public virtual float guitarLightingIntensity { get; set; } = 0.2f;

    public virtual string? lastPack { get; set; }

    public virtual string? lastSong { get; set; }

    [UseConverter(typeof(EnumConverter<SelectLevelCategoryViewController.LevelCategory>))]
    public virtual SelectLevelCategoryViewController.LevelCategory lastLevelCategory { get; set; }
}
