namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Host-neutral elemental sound intent. Intensity is authored normalized intent, not device gain or a loudness guarantee.</summary>
public sealed record ElementalSoundIntent
{
    public ElementalSoundIntent(string sourceId, ElementalIdentity element, double normalizedIntensity, long timestampNanoseconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        if (!double.IsFinite(normalizedIntensity) || normalizedIntensity is < 0d or > 1d) throw new ArgumentOutOfRangeException(nameof(normalizedIntensity));
        if (timestampNanoseconds < 0) throw new ArgumentOutOfRangeException(nameof(timestampNanoseconds));
        SourceId = sourceId.Trim(); Element = element; AudioProfileId = ElementalEmblemCatalog.Get(element).AudioProfileId;
        NormalizedIntensity = normalizedIntensity; TimestampNanoseconds = timestampNanoseconds;
    }
    public string SourceId { get; }
    public ElementalIdentity Element { get; }
    public string AudioProfileId { get; }
    public double NormalizedIntensity { get; }
    public long TimestampNanoseconds { get; }
}
