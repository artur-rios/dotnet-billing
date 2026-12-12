namespace ArturRios.Billing;

/// <summary>What a provider id stands for in a <see cref="PlanMap"/>: a plan code and cycle, or a product code.</summary>
/// <param name="Code">The app's plan or product code, lower-cased.</param>
/// <param name="Cycle">The plan's cycle; null for a one-off product.</param>
public sealed record PlanMapEntry(string Code, BillingCycles? Cycle);
