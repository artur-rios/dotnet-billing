namespace ArturRios.Billing.Tests.Settings;

[Trait("Category", "Unit")]
public class CouponMapTests
{
    private const string Setting = "FORTUNA_PADDLE_COUPON_IDS";

    [Fact]
    public void GivenTwoCoupons_WhenTheMapIsParsed_ThenEachCodeGivesItsDiscountIdInAnyCase()
    {
        // Act
        var map = CouponMap.Parse("launch:dsc_01, friends:dsc_02", Setting);

        // Assert
        Assert.Equal("dsc_01", map.IdFor("LAUNCH"));
        Assert.Equal("dsc_02", map.IdFor("friends"));
    }

    [Fact]
    public void GivenSpacesEmptyEntriesAndMixedCase_WhenTheMapIsParsed_ThenPartsAreTrimmedAndCodesMatchInAnyCase()
    {
        // Act
        var map = CouponMap.Parse(" , Launch : dsc_01 ,, ", Setting);

        // Assert
        Assert.Equal("dsc_01", map.IdFor("launch"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" , ,")]
    public void GivenAnUnsetOrEmptySetting_WhenTheMapIsParsed_ThenItIsEmpty(string? value)
    {
        // Act
        var map = CouponMap.Parse(value, Setting);

        // Assert
        Assert.Null(map.IdFor("launch"));
    }

    [Fact]
    public void GivenTheEmptyMap_WhenACodeIsAskedFor_ThenTheLookupIsNull()
    {
        Assert.Null(CouponMap.Empty.IdFor("launch"));
    }

    [Theory]
    [InlineData("launch")]
    [InlineData("launch:dsc_01:dsc_02")]
    [InlineData("launch:")]
    [InlineData(":dsc_01")]
    [InlineData("launch: ")]
    public void GivenAnEntryThatIsNotTwoNonEmptyParts_WhenTheMapIsParsed_ThenTheFailureNamesTheSettingAndForm(
        string entry)
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => CouponMap.Parse($"friends:dsc_02,{entry}", Setting));

        // Assert
        Assert.Contains(Setting, failure.Message, StringComparison.Ordinal);
        Assert.Contains("code:id", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenACodeTwiceInAnyCase_WhenTheMapIsParsed_ThenTheFailureNamesTheCode()
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() =>
            CouponMap.Parse("launch:dsc_01,LAUNCH:dsc_02", Setting));

        // Assert
        Assert.Contains("'launch'", failure.Message, StringComparison.Ordinal);
        Assert.Contains(Setting, failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenADiscountIdTwice_WhenTheMapIsParsed_ThenTheFailureNamesTheId()
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() =>
            CouponMap.Parse("launch:dsc_01,friends:dsc_01", Setting));

        // Assert
        Assert.Contains("'dsc_01'", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenDiscountIdsDifferingOnlyInCase_WhenTheMapIsParsed_ThenTheyAreDifferentIds()
    {
        // Act
        var map = CouponMap.Parse("launch:dsc_a,friends:DSC_A", Setting);

        // Assert
        Assert.Equal("DSC_A", map.IdFor("friends"));
    }

    [Fact]
    public void GivenACodeTheMapDoesNotHold_WhenItIsAskedFor_ThenTheLookupIsNull()
    {
        // Arrange
        var map = CouponMap.Parse("launch:dsc_01", Setting);

        // Act and Assert
        Assert.Null(map.IdFor("friends"));
        Assert.Null(map.IdFor(""));
        Assert.Null(map.IdFor(null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenABlankSettingName_WhenTheMapIsParsed_ThenItThrows(string? settingName)
    {
        Assert.Throws<ArgumentException>(() => CouponMap.Parse("launch:dsc_01", settingName!));
    }
}
