namespace ArturRios.Billing.Gateway;

/// <summary>What a card typed into the company's fields is for.</summary>
public enum CardEntryModes
{
    /// <summary>Pay the amount; the card is not kept.</summary>
    Pay,

    /// <summary>Pay the amount and save the card, to charge it later with the customer absent.</summary>
    PayAndSave,

    /// <summary>Only save the card, charging nothing; the amount is zero, in the currency it will be charged in.</summary>
    Save
}
