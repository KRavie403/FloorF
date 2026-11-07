public static class GuestScorer
{
    private const int LUCKY_DIGIT_SCORE = 2;
    private const int FEAR_DIGIT_SCORE = -3;
    private const int FORTUNE_SCORE = 1;
    private const int NUMEROLOGY_SCORE = 4;
    private const int LUCKY_RESULT_MIN = 2;
    private const int JACKPOT_RESULT_MIN = 6;
    private const int SKEPTIC_FOUR_DIGIT = 4;
    private const int PAIR_DIGIT_SCORE = 4;
    private const int TRIPLE_DIGIT_SCORE = 6;

    public static int Score(GuestDef guest, Plate plate, int? fortune)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
                return ScoreLucky(guest, plate)
                    + plate.CountDigit(guest.Fear) * FEAR_DIGIT_SCORE
                    + ScoreFortune(plate, fortune);
            case EGuestType.Collector:
                return ScoreRepeat(plate) + ScoreFortune(plate, fortune);
            case EGuestType.Numerologist:
                int numerology = plate.DigitSum == guest.TargetSum ? NUMEROLOGY_SCORE : 0;
                return numerology + ScoreFortune(plate, fortune);
            case EGuestType.Skeptic:
                return plate.CountDigit(SKEPTIC_FOUR_DIGIT) > 0 ? 2 : 1;
            default:
                return 1;
        }
    }

    public static ECellMark GetCellMark(GuestDef guest, Plate plate, int position)
    {
        char value = plate.GetChar(position);
        if (value < '0' || value > '9')
        {
            return ECellMark.None;
        }

        int digit = value - '0';
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
                if (digit == guest.Lucky)
                {
                    return ECellMark.Lucky;
                }

                return digit == guest.Fear ? ECellMark.Fear : ECellMark.None;
            case EGuestType.Collector:
                return plate.CountDigit(digit) > 1 ? ECellMark.Lucky : ECellMark.None;
            case EGuestType.Skeptic:
                return digit == SKEPTIC_FOUR_DIGIT ? ECellMark.Lucky : ECellMark.None;
            default:
                return ECellMark.None;
        }
    }

    public static EStayResult GetResult(int score)
    {
        if (score < 0)
        {
            return EStayResult.Scared;
        }

        if (score < LUCKY_RESULT_MIN)
        {
            return EStayResult.Calm;
        }

        return score < JACKPOT_RESULT_MIN ? EStayResult.Lucky : EStayResult.Jackpot;
    }

    public static int GetStars(EStayResult result)
    {
        return (int)result;
    }

    private static int ScoreLucky(GuestDef guest, Plate plate)
    {
        return plate.CountDigit(guest.Lucky) * LUCKY_DIGIT_SCORE;
    }

    private static int ScoreRepeat(Plate plate)
    {
        switch (plate.MaxRepeat)
        {
            case 2:
                return PAIR_DIGIT_SCORE;
            case 3:
                return TRIPLE_DIGIT_SCORE;
            default:
                return 0;
        }
    }

    private static int ScoreFortune(Plate plate, int? fortune)
    {
        if (!fortune.HasValue)
        {
            return 0;
        }

        return plate.CountDigit(fortune.Value) > 0 ? FORTUNE_SCORE : 0;
    }
}
