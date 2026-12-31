namespace ArturRios.Billing.Tests.Settings;

[Trait("Category", "Unit")]
public class PlanMapTests
{
    private const string Setting = "FORTUNA_PADDLE_PRICE_IDS";

    [Fact]
    public void GivenAPlanAndAProduct_WhenTheMapIsParsed_ThenEachCodeAndCycleGivesItsProviderId()
    {
        // Act
        var map = PlanMap.Parse("pro:pri_m:pri_y, ebook:pri_e", Setting);

        // Assert
        Assert.Equal("pri_m", map.IdFor("pro", BillingCycles.Monthly));
        Assert.Equal("pri_y", map.IdFor("pro", BillingCycles.Yearly));
        Assert.Equal("pri_e", map.IdFor("ebook", null));
    }

    [Fact]
    public void GivenAPlanAndAProduct_WhenTheirProviderIdsAreLookedUp_ThenEachGivesItsCodeAndCycle()
    {
        // Act
        var map = PlanMap.Parse("pro:pri_m:pri_y, ebook:pri_e", Setting);

        // Assert
        Assert.Equal(new PlanMapEntry("pro", BillingCycles.Monthly), map.Find("pri_m"));
        Assert.Equal(new PlanMapEntry("pro", BillingCycles.Yearly), map.Find("pri_y"));
        Assert.Equal(new PlanMapEntry("ebook", null), map.Find("pri_e"));
    }

    [Fact]
    public void GivenSpacesAndEmptyEntries_WhenTheMapIsParsed_ThenEachPartIsTrimmedAndEmptyEntriesAreIgnored()
    {
        // Act
        var map = PlanMap.Parse(" , pro : pri_m : pri_y ,, ebook :pri_e ,", Setting);

        // Assert
        Assert.Equal("pri_m", map.IdFor("pro", BillingCycles.Monthly));
        Assert.Equal("pri_y", map.IdFor("pro", BillingCycles.Yearly));
        Assert.Equal("pri_e", map.IdFor("ebook", null));
    }

    [Fact]
    public void GivenCodesInMixedCase_WhenTheMapIsParsedAndAsked_ThenCodesMatchInAnyCaseAndAreHeldLowerCased()
    {
        // Act
        var map = PlanMap.Parse("Pro:pri_m:pri_y,EBook:pri_e", Setting);

        // Assert
        Assert.Equal("pri_m", map.IdFor("PRO", BillingCycles.Monthly));
        Assert.Equal("pri_e", map.IdFor("ebook", null));
        Assert.Equal(new PlanMapEntry("pro", BillingCycles.Yearly), map.Find("pri_y"));
        Assert.Equal(new PlanMapEntry("ebook", null), map.Find("pri_e"));
    }

    [Theory]
    [InlineData("pro")]
    [InlineData("pro:pri_m:pri_y:pri_x")]
    [InlineData("pro::pri_y")]
    [InlineData("pro:pri_m: ")]
    [InlineData(":pri_e")]
    [InlineData("ebook:")]
    public void GivenAnEntryThatIsNotTwoOrThreeNonEmptyParts_WhenTheMapIsParsed_ThenTheFailureNamesTheSettingAndForm(
        string entry)
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => PlanMap.Parse($"basic:pri_b1:pri_b2,{entry}", Setting));

        // Assert
        Assert.Contains(Setting, failure.Message, StringComparison.Ordinal);
        Assert.Contains("code:monthlyId:yearlyId", failure.Message, StringComparison.Ordinal);
        Assert.Contains("code:id", failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("pro:pri_1:pri_2,PRO:pri_3:pri_4")]
    [InlineData("pro:pri_1:pri_2,pro:pri_3")]
    [InlineData("pro:pri_1,Pro:pri_2")]
    public void GivenACodeTwiceInAnyCase_WhenTheMapIsParsed_ThenTheFailureNamesTheCode(string value)
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => PlanMap.Parse(value, Setting));

        // Assert
        Assert.Contains("'pro'", failure.Message, StringComparison.Ordinal);
        Assert.Contains(Setting, failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("pro:pri_1:pri_2,team:pri_2:pri_3")]
    [InlineData("pro:pri_2:pri_2")]
    [InlineData("pro:pri_1:pri_9,ebook:pri_2,book:pri_2")]
    public void GivenAProviderIdTwice_WhenTheMapIsParsed_ThenTheFailureNamesTheId(string value)
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => PlanMap.Parse(value, Setting));

        // Assert
        Assert.Contains("'pri_2'", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenProviderIdsDifferingOnlyInCase_WhenTheMapIsParsed_ThenTheyAreDifferentIds()
    {
        // Act
        var map = PlanMap.Parse("pro:pri_a:PRI_A", Setting);

        // Assert
        Assert.Equal(new PlanMapEntry("pro", BillingCycles.Monthly), map.Find("pri_a"));
        Assert.Equal(new PlanMapEntry("pro", BillingCycles.Yearly), map.Find("PRI_A"));
    }

    [Fact]
    public void GivenTheAppsPlanCodes_WhenTheMapHoldsExactlyThem_ThenItParses()
    {
        // Act
        var map = PlanMap.Parse("pro:pri_1:pri_2,team:pri_3:pri_4,ebook:pri_5", Setting, ["Team", "pro"]);

        // Assert
        Assert.Equal("pri_3", map.IdFor("team", BillingCycles.Monthly));
    }

    [Fact]
    public void GivenTheAppsPlanCodes_WhenTheMapLacksSomeAndHoldsOthers_ThenTheFailureNamesEachOne()
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() =>
            PlanMap.Parse("pro:pri_1:pri_2,legacy:pri_3:pri_4,old:pri_5:pri_6", Setting, ["pro", "team", "scale"]));

        // Assert
        Assert.Contains(Setting, failure.Message, StringComparison.Ordinal);
        Assert.All(["'team'", "'scale'", "'legacy'", "'old'"],
            code => Assert.Contains(code, failure.Message, StringComparison.Ordinal));
        Assert.DoesNotContain("'pro'", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenTheAppsPlanCodes_WhenAProductSharesNoneOfThem_ThenTheProductIsNotCountedAsAPlan()
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() =>
            PlanMap.Parse("ebook:pri_5", Setting, ["pro"]));

        // Assert
        Assert.Contains("'pro'", failure.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("'ebook'", failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" , ")]
    public void GivenAnEmptySettingAndNoPlanCodes_WhenTheMapIsParsed_ThenItHoldsNothing(string? value)
    {
        // Act
        var map = PlanMap.Parse(value, Setting);

        // Assert
        Assert.Null(map.IdFor("pro", BillingCycles.Monthly));
        Assert.Null(map.Find("pri_1"));
    }

    [Fact]
    public void GivenAnEmptySettingAndThePlanCodes_WhenTheMapIsParsed_ThenTheFailureNamesEveryCode()
    {
        // Act
        var failure = Assert.Throws<InvalidOperationException>(() => PlanMap.Parse("", Setting, ["pro", "team"]));

        // Assert
        Assert.Contains("'pro'", failure.Message, StringComparison.Ordinal);
        Assert.Contains("'team'", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GivenAPlanAndAProduct_WhenAskedForCodesOrCyclesItDoesNotHold_ThenTheLookupsAreNull()
    {
        // Arrange
        var map = PlanMap.Parse("pro:pri_m:pri_y,ebook:pri_e", Setting);

        // Act and Assert
        Assert.Null(map.IdFor("team", BillingCycles.Monthly));
        Assert.Null(map.IdFor("pro", null));
        Assert.Null(map.IdFor("ebook", BillingCycles.Monthly));
        Assert.Null(map.IdFor(null!, BillingCycles.Monthly));
        Assert.Null(map.Find("pri_unknown"));
        Assert.Null(map.Find("PRI_M"));
        Assert.Null(map.Find(null!));
    }

    [Fact]
    public void GivenPlansAndProducts_WhenTheProviderIdsAreListed_ThenEveryIdIsThereInTheSettingsOrder()
    {
        // Arrange
        var map = PlanMap.Parse("pro:pri_m:pri_y, ebook:pri_e, Team:pri_tm:pri_ty", Setting);

        // Act
        var ids = map.ProviderIds;

        // Assert
        Assert.Equal(["pri_m", "pri_y", "pri_e", "pri_tm", "pri_ty"], ids);
    }

    [Fact]
    public void GivenAMap_WhenEachListedProviderIdIsLookedUp_ThenEachGivesItsEntryAndItsEntryGivesItBack()
    {
        // Arrange
        var map = PlanMap.Parse("pro:pri_m:pri_y, ebook:pri_e", Setting);

        // Act and Assert
        Assert.All(map.ProviderIds, id =>
        {
            var entry = map.Find(id);
            Assert.NotNull(entry);
            Assert.Equal(id, map.IdFor(entry.Code, entry.Cycle));
        });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" , ,")]
    public void GivenAnEmptyOrUnsetSetting_WhenTheProviderIdsAreListed_ThenThereAreNone(string? value)
    {
        // Act
        var map = PlanMap.Parse(value, Setting);

        // Assert
        Assert.Empty(map.ProviderIds);
    }

    [Fact]
    public void GivenTheListedProviderIds_WhenACallerTriesToChangeThem_ThenTheMapKeepsItsOwn()
    {
        // Arrange
        var map = PlanMap.Parse("pro:pri_m:pri_y", Setting);
        var list = Assert.IsAssignableFrom<IList<string>>(map.ProviderIds);

        // Act and Assert
        Assert.Throws<NotSupportedException>(() => list.Add("pri_other"));
        Assert.Throws<NotSupportedException>(() => list[0] = "pri_other");
        Assert.Equal(["pri_m", "pri_y"], map.ProviderIds);
        Assert.Same(map.ProviderIds, map.ProviderIds);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GivenABlankSettingName_WhenTheMapIsParsed_ThenItThrows(string? settingName)
    {
        Assert.Throws<ArgumentException>(() => PlanMap.Parse("pro:pri_m:pri_y", settingName!));
    }
}
