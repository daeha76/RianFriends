using FluentAssertions;
using RianFriends.Domain.Friend.Collection;
using RianFriends.Domain.Learning;

namespace RianFriends.Domain.Tests.Friend;

[Trait("Category", "Unit")]
public class UnlockConditionTests
{
    private static UserUnlockContext BuildContext(
        int totalMessages = 0,
        int empathyUsed = 0,
        bool isOnboarding = false,
        (string Language, LanguageLevel Level)[]? levels = null)
    {
        var dict = new Dictionary<string, LanguageLevel>();
        if (levels is not null)
        {
            foreach (var (lang, level) in levels)
            {
                dict[lang] = level;
            }
        }

        return new UserUnlockContext(
            TotalMessagesSent: totalMessages,
            EmpathyModeUsedCount: empathyUsed,
            IsOnboardingChoice: isOnboarding,
            LanguageLevels: dict);
    }

    // ── OnboardingChoice ─────────────────────────────────────

    [Fact]
    public void Onboarding_WhenUserIsOnboardingChoice_ShouldSatisfy()
    {
        var condition = UnlockCondition.Onboarding();
        var ctx = BuildContext(isOnboarding: true);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    [Fact]
    public void Onboarding_WhenUserIsNotOnboardingChoice_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.Onboarding();
        var ctx = BuildContext(isOnboarding: false);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }

    // ── TotalMessages ────────────────────────────────────────

    [Fact]
    public void TotalMessages_BelowThreshold_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.TotalMessages(50);
        var ctx = BuildContext(totalMessages: 49);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }

    [Fact]
    public void TotalMessages_EqualToThreshold_ShouldSatisfy()
    {
        var condition = UnlockCondition.TotalMessages(50);
        var ctx = BuildContext(totalMessages: 50);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    [Fact]
    public void TotalMessages_AboveThreshold_ShouldSatisfy()
    {
        var condition = UnlockCondition.TotalMessages(50);
        var ctx = BuildContext(totalMessages: 9999);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    // ── LanguageLevel ────────────────────────────────────────

    [Fact]
    public void LanguageLevel_WhenUserLevelAtLeastRequired_ShouldSatisfy()
    {
        var condition = UnlockCondition.LanguageLevelAtLeast("en", LanguageLevel.Elementary);
        var ctx = BuildContext(levels: [("en", LanguageLevel.Middle)]);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    [Fact]
    public void LanguageLevel_WhenUserLevelBelowRequired_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.LanguageLevelAtLeast("en", LanguageLevel.Middle);
        var ctx = BuildContext(levels: [("en", LanguageLevel.Elementary)]);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }

    [Fact]
    public void LanguageLevel_WhenLanguageNotTracked_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.LanguageLevelAtLeast("zh-CN", LanguageLevel.Elementary);
        var ctx = BuildContext(levels: [("en", LanguageLevel.Advanced)]);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }

    // ── EmpathyModeUsed ──────────────────────────────────────

    [Fact]
    public void EmpathyModeUsed_BelowMinimum_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.EmpathyModeUsed(10);
        var ctx = BuildContext(empathyUsed: 9);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }

    [Fact]
    public void EmpathyModeUsed_AtMinimum_ShouldSatisfy()
    {
        var condition = UnlockCondition.EmpathyModeUsed(10);
        var ctx = BuildContext(empathyUsed: 10);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    // ── AND combinator ───────────────────────────────────────

    [Fact]
    public void And_AllRequirementsMet_ShouldSatisfy()
    {
        var condition = UnlockCondition.All(
            UnlockCondition.TotalMessages(500),
            UnlockCondition.LanguageLevelAtLeast("en", LanguageLevel.Elementary));

        var ctx = BuildContext(
            totalMessages: 600,
            levels: [("en", LanguageLevel.Elementary)]);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    [Fact]
    public void And_OneRequirementMissing_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.All(
            UnlockCondition.TotalMessages(500),
            UnlockCondition.LanguageLevelAtLeast("en", LanguageLevel.Elementary));

        var ctx = BuildContext(
            totalMessages: 600,
            levels: [("en", LanguageLevel.Infant)]);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }

    // ── OR combinator ────────────────────────────────────────

    [Fact]
    public void Or_AnyRequirementMet_ShouldSatisfy()
    {
        var condition = UnlockCondition.Any(
            UnlockCondition.TotalMessages(10_000),
            UnlockCondition.EmpathyModeUsed(5));

        var ctx = BuildContext(totalMessages: 0, empathyUsed: 5);

        condition.IsSatisfiedBy(ctx).Should().BeTrue();
    }

    [Fact]
    public void Or_NoRequirementMet_ShouldNotSatisfy()
    {
        var condition = UnlockCondition.Any(
            UnlockCondition.TotalMessages(10_000),
            UnlockCondition.EmpathyModeUsed(5));

        var ctx = BuildContext(totalMessages: 100, empathyUsed: 1);

        condition.IsSatisfiedBy(ctx).Should().BeFalse();
    }
}
