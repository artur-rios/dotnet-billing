namespace ArturRios.Billing;

/// <summary>
/// The one setting that maps each plan code and cycle, and each one-off product code, to the provider's own id:
/// comma-separated <c>code:monthlyId:yearlyId</c> entries for plans and <c>code:id</c> entries for products. Every
/// code and every provider id appears once. Codes match in any case and are held lower-cased; provider ids are
/// compared exactly.
/// </summary>
public sealed class PlanMap
{
    private const string ExpectedForm =
        "comma-separated entries, code:monthlyId:yearlyId for a plan and code:id for a one-off product";

    private readonly Dictionary<PlanMapEntry, string> _ids;
    private readonly Dictionary<string, PlanMapEntry> _entries;

    private PlanMap(
        Dictionary<PlanMapEntry, string> ids, Dictionary<string, PlanMapEntry> entries, List<string> providerIds)
    {
        _ids = ids;
        _entries = entries;
        ProviderIds = providerIds.AsReadOnly();
    }

    /// <summary>
    /// Every provider id the map holds, each once, in the setting's order: a plan's monthly id, then its yearly id.
    /// A provider package lists them to ask its provider for exactly the prices the app sells, and
    /// <see cref="Find"/> gives what each stands for. The list is read-only and empty for an empty map.
    /// </summary>
    public IReadOnlyList<string> ProviderIds { get; }

    /// <summary>Reads a plan map setting.</summary>
    /// <param name="value">The setting's value; null or empty gives an empty map.</param>
    /// <param name="settingName">The setting's full name, which every failure names.</param>
    /// <param name="requiredPlanCodes">
    /// The app's plan codes, when it passes them: the map must then hold exactly these plans, in any case.
    /// </param>
    /// <returns>The map.</returns>
    /// <exception cref="ArgumentException"><paramref name="settingName"/> is null, empty or white space.</exception>
    /// <exception cref="InvalidOperationException">
    /// The start-up failure: an entry is not two or three non-empty parts (naming the setting and the expected form),
    /// a code or a provider id appears twice (naming it), or the map lacks some of
    /// <paramref name="requiredPlanCodes"/> or holds others (naming each).
    /// </exception>
    public static PlanMap Parse(string? value, string settingName, IEnumerable<string>? requiredPlanCodes = null)
    {
        Guard.NotBlank(settingName, nameof(settingName));
        var ids = new Dictionary<PlanMapEntry, string>();
        var entries = new Dictionary<string, PlanMapEntry>(StringComparer.Ordinal);
        var providerIds = new List<string>();
        var codes = new HashSet<string>(StringComparer.Ordinal);
        var planCodes = new List<string>();

        foreach (var parts in MapEntries.Split(value))
        {
            if (parts.Length is not (2 or 3) || !MapEntries.AllPartsSet(parts))
            {
                throw new InvalidOperationException($"The setting {settingName} is invalid: expected {ExpectedForm}.");
            }

            var code = MapEntries.Code(parts[0]);
            if (!codes.Add(code))
            {
                throw MapEntries.Duplicate(settingName, "code", code);
            }

            if (parts.Length == 3)
            {
                planCodes.Add(code);
                Add(new PlanMapEntry(code, BillingCycles.Monthly), parts[1]);
                Add(new PlanMapEntry(code, BillingCycles.Yearly), parts[2]);
            }
            else
            {
                Add(new PlanMapEntry(code, null), parts[1]);
            }
        }

        if (requiredPlanCodes is not null)
        {
            CheckPlanCodes(settingName, planCodes, requiredPlanCodes);
        }

        return new PlanMap(ids, entries, providerIds);

        void Add(PlanMapEntry entry, string id)
        {
            if (!entries.TryAdd(id, entry))
            {
                throw MapEntries.Duplicate(settingName, "provider id", id);
            }

            ids[entry] = id;
            providerIds.Add(id);
        }
    }

    /// <summary>The provider id of a plan code and cycle, or of a product code.</summary>
    /// <param name="code">The app's plan or product code, in any case.</param>
    /// <param name="cycle">The plan's cycle; null to ask for a one-off product.</param>
    /// <returns>The provider id, or null when the map holds none.</returns>
    public string? IdFor(string code, BillingCycles? cycle) =>
        code is not null && _ids.TryGetValue(new PlanMapEntry(MapEntries.Code(code), cycle), out var id) ? id : null;

    /// <summary>The plan code and cycle, or the product code, of a provider id.</summary>
    /// <param name="providerId">The provider's id, compared exactly.</param>
    /// <returns>What the id stands for, or null when the id is not in the map.</returns>
    public PlanMapEntry? Find(string providerId) =>
        providerId is not null && _entries.TryGetValue(providerId, out var entry) ? entry : null;

    private static void CheckPlanCodes(string settingName, List<string> planCodes, IEnumerable<string> requiredPlanCodes)
    {
        var required = requiredPlanCodes.Select(MapEntries.Code).Distinct().ToList();
        var lacking = required.Except(planCodes).ToList();
        var extra = planCodes.Except(required).ToList();
        if (lacking.Count == 0 && extra.Count == 0)
        {
            return;
        }

        var problems = new List<string>();
        if (lacking.Count > 0)
        {
            problems.Add($"it lacks the plan codes {Quote(lacking)}");
        }

        if (extra.Count > 0)
        {
            problems.Add($"it holds the plan codes {Quote(extra)}, which the app does not have");
        }

        throw new InvalidOperationException(
            $"The setting {settingName} does not match the app's plan codes: {string.Join("; ", problems)}.");

        static string Quote(IEnumerable<string> codes) => string.Join(", ", codes.Select(code => $"'{code}'"));
    }
}
