namespace WebGpuSharp;

public ref struct InstanceDescriptor
{
    public ReadOnlySpan<InstanceFeatureName> RequiredFeatures = [];
    public InstanceLimits? RequiredLimits = null;

    /// <summary>Dawn toggle names to enable. Ignored in browser builds.</summary>
    public ReadOnlySpan<string> EnabledToggles;

    /// <summary>Dawn toggle names to disable. Ignored in browser builds.</summary>
    public ReadOnlySpan<string> DisabledToggles;

    /// <summary>Optional native Dawn instance settings. Ignored in browser builds.</summary>
    public DawnInstanceOptions? DawnOptions;

    public InstanceDescriptor()
    {
    }
}
