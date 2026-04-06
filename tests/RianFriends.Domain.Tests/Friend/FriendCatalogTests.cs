using FluentAssertions;
using RianFriends.Domain.Friend;
using RianFriends.Domain.Friend.Collection;
using RianFriends.Domain.Learning;

namespace RianFriends.Domain.Tests.Friend;

[Trait("Category", "Unit")]
public class FriendCatalogTests
{
    [Fact]
    public void Seed_ShouldReturnExactlyEightCharacters()
    {
        var catalog = FriendCatalogSeed.All();

        catalog.Should().HaveCount(8);
    }

    [Fact]
    public void Seed_ShouldHaveUniqueCatalogIds()
    {
        var catalog = FriendCatalogSeed.All();

        catalog.Select(c => c.CatalogId).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Seed_ShouldHaveUniqueDisplayOrder()
    {
        var catalog = FriendCatalogSeed.All();

        catalog.Select(c => c.DisplayOrder).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Seed_DisplayOrderShouldStartAtOne()
    {
        var catalog = FriendCatalogSeed.All();

        catalog.Min(c => c.DisplayOrder).Should().Be(1);
    }

    [Fact]
    public void Seed_FirstCharacterShouldBeOnboardingUnlock()
    {
        var first = FriendCatalogSeed.All().OrderBy(c => c.DisplayOrder).First();

        first.CatalogId.Should().Be("nabi");
        first.UnlockCondition.IsSatisfiedBy(new UserUnlockContext(
            TotalMessagesSent: 0,
            EmpathyModeUsedCount: 0,
            IsOnboardingChoice: true,
            LanguageLevels: new Dictionary<string, LanguageLevel>()))
            .Should().BeTrue();
    }

    [Fact]
    public void Seed_DefaultEmpathyGauge_ShouldBeWithinRange()
    {
        var catalog = FriendCatalogSeed.All();

        foreach (var entry in catalog)
        {
            entry.DefaultEmpathyGauge.Should().BeInRange(0, 100);
        }
    }

    [Fact]
    public void Seed_AllEntriesShouldHaveValidPersonality()
    {
        var catalog = FriendCatalogSeed.All();

        foreach (var entry in catalog)
        {
            Enum.IsDefined(typeof(PersonalityType), entry.Personality).Should().BeTrue();
        }
    }

    [Fact]
    public void Create_WithInvalidEmpathyGauge_ShouldThrow()
    {
        var act = () => new FriendCatalogEntry(
            catalogId: "test",
            displayOrder: 1,
            defaultName: "Test",
            personality: PersonalityType.Playful,
            speechStyle: SpeechStyle.Casual,
            defaultEmpathyGauge: 150,
            unlockCondition: UnlockCondition.Onboarding());

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
