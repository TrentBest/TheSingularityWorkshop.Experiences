namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>The result of resolving one declared edge between two exact Experience revisions.</summary>
public sealed record ExperienceRelationshipResolution(
    bool Success,
    ExperienceRelationship? Relationship,
    IReadOnlyList<ContractIssue> Issues);

/// <summary>
/// Resolves an authored relationship declaration for one exact source/target pair.
/// This is pure domain validation: it does not discover repositories, load artifacts, or transition a host.
/// </summary>
public static class ExperienceRelationshipResolver
{
    public static ExperienceRelationshipResolution Resolve(
        ExperienceRevisionReference source,
        ExperienceDestinationDescriptor destination,
        ExperienceRelationshipKind kind,
        ContractVersion contractVersion,
        IEnumerable<ExperienceRelationship> relationships)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(relationships);

        var issues = new List<ContractIssue>();
        try
        {
            source.Validate();
            destination.Validate();
        }
        catch (InvalidOperationException exception)
        {
            return Failure("relationship.invalid-endpoint", exception.Message);
        }

        if (!Enum.IsDefined(kind))
            return Failure("relationship.invalid-kind", "The requested Experience relationship kind is not recognized.");

        if (source.IdentifiesSameRevision(destination.Revision))
            return Failure("relationship.self-edge", "A relationship cannot connect an Experience revision to itself.");

        if (!destination.SupportedRelationships.Contains(kind))
            return Failure("relationship.destination-unsupported",
                $"Destination '{destination.Revision.ExperienceKey}' does not declare support for {kind}.");

        var declarations = relationships.ToArray();
        if (declarations.Any(item => item is null))
            return Failure("relationship.null-declaration", "The relationship catalog contains a null declaration.");

        foreach (var declaration in declarations)
        {
            try
            {
                declaration.Validate();
            }
            catch (InvalidOperationException exception)
            {
                issues.Add(new("relationship.invalid-declaration", exception.Message));
            }
        }

        if (issues.Count > 0)
            return new(false, null, issues);

        var matches = declarations
            .Where(item =>
                item.Kind == kind &&
                item.Source.IdentifiesSameRevision(source) &&
                item.Target.IdentifiesSameRevision(destination.Revision) &&
                item.ContractVersions.Contains(contractVersion))
            .OrderBy(item => item.ContractId, StringComparer.Ordinal)
            .ToArray();

        if (matches.Length == 0)
            return Failure("relationship.not-declared",
                $"No {kind} relationship from '{source.ExperienceKey}@{source.Version}' to '{destination.Revision.ExperienceKey}@{destination.Revision.Version}' accepts contract {contractVersion}.");

        if (matches.Length > 1)
            return Failure("relationship.ambiguous",
                $"More than one {kind} relationship declaration matches the exact source, destination, and contract version.");

        return new(true, matches[0], Array.Empty<ContractIssue>());
    }

    private static ExperienceRelationshipResolution Failure(string code, string message) =>
        new(false, null, [new ContractIssue(code, message)]);
}

/// <summary>A host's declared semantic capability versions, independent of a specific provider artifact.</summary>
public sealed record ExperienceHostCompatibilityResolution(
    bool Compatible,
    IReadOnlyList<HostCapabilitySelection> Selections,
    IReadOnlyList<ContractIssue> Issues);

public sealed record HostCapabilitySelection(string CapabilityId, ContractVersion ContractVersion);

/// <summary>
/// Checks the Experience's semantic requirements against one host capability declaration.
/// When multiple compatible versions are available, the highest version is selected deterministically.
/// This does not prove that the host implementation is correct or currently operational.
/// </summary>
public static class ExperienceHostCompatibilityResolver
{
    public static ExperienceHostCompatibilityResolution Resolve(
        IEnumerable<SemanticInteractionRequirement> requirements,
        IEnumerable<ProvidedSemanticCapability> hostCapabilities)
    {
        ArgumentNullException.ThrowIfNull(requirements);
        ArgumentNullException.ThrowIfNull(hostCapabilities);

        var requirementList = requirements.ToArray();
        var capabilityList = hostCapabilities.ToArray();
        var issues = new List<ContractIssue>();
        var selections = new List<HostCapabilitySelection>();
        var requirementIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var requirement in requirementList)
        {
            if (requirement is null)
            {
                issues.Add(new("host.requirement.invalid", "The requirement list contains a null entry."));
                continue;
            }

            if (string.IsNullOrWhiteSpace(requirement.CapabilityId) ||
                !string.Equals(requirement.CapabilityId, requirement.CapabilityId.Trim(), StringComparison.Ordinal) ||
                requirement.CapabilityId.Any(char.IsControl) ||
                requirement.ContractVersions is null ||
                !requirement.ContractVersions.IsValid)
            {
                issues.Add(new("host.requirement.invalid", "A host compatibility requirement has an invalid capability ID or version range."));
                continue;
            }

            if (!requirementIds.Add(requirement.CapabilityId))
            {
                issues.Add(new("host.requirement.duplicate", $"The requirement set contains duplicate capability ID '{requirement.CapabilityId}'."));
                continue;
            }

            var matches = capabilityList
                .Where(capability => capability is not null &&
                    string.Equals(capability.CapabilityId, requirement.CapabilityId, StringComparison.Ordinal) &&
                    IsValidVersion(capability.ContractVersion) &&
                    requirement.ContractVersions.Contains(capability.ContractVersion))
                .Select(capability => capability.ContractVersion)
                .Distinct()
                .OrderByDescending(version => version)
                .ToArray();

            if (matches.Length == 0)
            {
                if (requirement.Required)
                    issues.Add(new("host.capability.missing",
                        $"The host does not provide required capability '{requirement.CapabilityId}' in range {requirement.ContractVersions}."));
                continue;
            }

            selections.Add(new(requirement.CapabilityId, matches[0]));
        }

        if (capabilityList.Any(capability => capability is null ||
            string.IsNullOrWhiteSpace(capability.CapabilityId) ||
            !IsValidVersion(capability.ContractVersion)))
            issues.Add(new("host.capability.invalid", "The host capability declaration contains an invalid entry."));

        var ordered = selections
            .OrderBy(item => item.CapabilityId, StringComparer.Ordinal)
            .ToArray();

        return new(issues.Count == 0, issues.Count == 0 ? ordered : Array.Empty<HostCapabilitySelection>(), issues);
    }

    private static bool IsValidVersion(ContractVersion version) =>
        version.Major >= 0 && version.Minor >= 0 && version.Patch >= 0;
}
