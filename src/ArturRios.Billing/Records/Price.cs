namespace ArturRios.Billing;

/// <summary>The price of a plan or a one-off product, with one amount per currency it is sold in.</summary>
public sealed record Price
{
    /// <summary>Creates a price.</summary>
    /// <param name="code">The app's plan or product code.</param>
    /// <param name="cycle">The plan's cycle; null for a one-off product.</param>
    /// <param name="amounts">One amount per currency the price is sold in: at least one, and no currency twice.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="code"/> is empty, or <paramref name="amounts"/> is empty, holds a null, or holds a currency
    /// twice.
    /// </exception>
    public Price(string code, BillingCycles? cycle, IEnumerable<PriceAmount> amounts)
    {
        Code = Guard.NotBlank(code, nameof(code));
        Cycle = cycle;
        var copy = (amounts ?? throw new ArgumentException("A price needs its amounts.", nameof(amounts))).ToArray();
        if (copy.Length == 0)
        {
            throw new ArgumentException("A price needs at least one amount.", nameof(amounts));
        }

        if (copy.Any(amount => amount is null))
        {
            throw new ArgumentException("A price's amounts must not hold a null.", nameof(amounts));
        }

        if (copy.DistinctBy(amount => amount.CurrencyCode).Count() != copy.Length)
        {
            throw new ArgumentException("A price must not hold two amounts in the same currency.", nameof(amounts));
        }

        Amounts = Array.AsReadOnly(copy);
    }

    /// <summary>The app's plan or product code.</summary>
    public string Code { get; }

    /// <summary>The plan's cycle; null for a one-off product.</summary>
    public BillingCycles? Cycle { get; }

    /// <summary>One amount per currency the price is sold in: at least one, and no currency twice.</summary>
    public IReadOnlyList<PriceAmount> Amounts { get; }

    /// <summary>Whether <paramref name="other"/> has the same code, cycle and amounts, in the same order.</summary>
    /// <param name="other">The price to compare with.</param>
    /// <returns>True when the two prices are the same.</returns>
    public bool Equals(Price? other) =>
        other is not null && Code == other.Code && Cycle == other.Cycle && Amounts.SequenceEqual(other.Amounts);

    /// <summary>A hash of the code, the cycle and the amounts.</summary>
    /// <returns>The hash code.</returns>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Code);
        hash.Add(Cycle);
        foreach (var amount in Amounts)
        {
            hash.Add(amount);
        }

        return hash.ToHashCode();
    }
}
