using NUnit.Framework;

public class GuestScorerTests
{
    [TestCase("407", -1, EStayResult.Scared)]
    [TestCase("F07", 2, EStayResult.Lucky)]
    [TestCase("777", 6, EStayResult.Jackpot)]
    [TestCase("404", -6, EStayResult.Scared)]
    [TestCase("101", 0, EStayResult.Calm)]
    public void Believer_FollowsDesignExamples(string plate, int score, EStayResult result)
    {
        int actual = GuestScorer.Score(TestNights.Believer(7, 4), Plate.Parse(plate), null);
        Assert.AreEqual(score, actual);
        Assert.AreEqual(result, GuestScorer.GetResult(actual));
    }

    [Test]
    public void Fortune_AddsOnceRegardlessOfCount()
    {
        Assert.AreEqual(1, GuestScorer.Score(TestNights.Believer(7, 4), Plate.Parse("808"), 8));
    }

    [Test]
    public void Numerologist_ScoresOnDigitSum()
    {
        GuestDef guest = new GuestDef { Type = "numerologist", TargetSum = 9 };
        Assert.AreEqual(4, GuestScorer.Score(guest, Plate.Parse("207"), null));
        Assert.AreEqual(0, GuestScorer.Score(guest, Plate.Parse("208"), null));
        Assert.AreEqual(4, GuestScorer.Score(guest, Plate.Parse("F09"), null));
    }

    [Test]
    public void Skeptic_IsLuckyOnlyWithVisibleFourAndIgnoresFortune()
    {
        GuestDef guest = TestNights.Guest("skeptic");
        Assert.AreEqual(1, GuestScorer.Score(guest, Plate.Parse("F01"), 1));
        Assert.AreEqual(2, GuestScorer.Score(guest, Plate.Parse("F04"), null));
    }

    [TestCase("101", 4)]
    [TestCase("707", 4)]
    [TestCase("777", 6)]
    [TestCase("102", 0)]
    [TestCase("F77", 4)]
    [TestCase("F07", 0)]
    public void Collector_ScoresOnRepeatedDigits(string plate, int score)
    {
        Assert.AreEqual(score, GuestScorer.Score(TestNights.Guest("collector"), Plate.Parse(plate), null));
    }

    [Test]
    public void Auditor_AlwaysScoresOne()
    {
        Assert.AreEqual(1, GuestScorer.Score(TestNights.Guest("auditor"), Plate.Parse("444"), 4));
    }

    [TestCase(-1, 0)]
    [TestCase(1, 1)]
    [TestCase(5, 2)]
    [TestCase(6, 3)]
    public void Stars_MatchResultTable(int score, int stars)
    {
        Assert.AreEqual(stars, GuestScorer.GetStars(GuestScorer.GetResult(score)));
    }
}
