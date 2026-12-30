public static class GuestScorer
{
    private const int LUCKY_DIGIT_SCORE = 2;
    private const int FEAR_DIGIT_SCORE = -3;
    private const int LUCKY_RESULT_MIN = 2;
    private const int JACKPOT_RESULT_MIN = 6;
    private const int SKEPTIC_FOUR_DIGIT = 4;
    private const int SKEPTIC_BASE_SCORE = 1;
    private const int SKEPTIC_PER_FOUR_SCORE = 2;
    private const int PAIR_DIGIT_SCORE = 4;
    private const int TRIPLE_DIGIT_SCORE = 6;

    public static int Score(GuestDef guest, Plate plate)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
            case EGuestType.Sleeper:
                return plate.CountDigit(guest.Lucky) * LUCKY_DIGIT_SCORE + plate.CountDigit(guest.Fear) * FEAR_DIGIT_SCORE;
            case EGuestType.Collector:
                return ScoreRepeat(plate);
            default:
                return SKEPTIC_BASE_SCORE + plate.CountDigit(SKEPTIC_FOUR_DIGIT) * SKEPTIC_PER_FOUR_SCORE;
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
            case EGuestType.Sleeper:
                if (digit == guest.Lucky)
                {
                    return ECellMark.Lucky;
                }

                return digit == guest.Fear ? ECellMark.Fear : ECellMark.None;
            case EGuestType.Collector:
                return plate.CountDigit(digit) > 1 ? ECellMark.Lucky : ECellMark.None;
            default:
                return digit == SKEPTIC_FOUR_DIGIT ? ECellMark.Lucky : ECellMark.None;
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
}
