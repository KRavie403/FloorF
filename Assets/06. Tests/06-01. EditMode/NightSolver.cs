using System;
using System.Collections.Generic;

public class NightSolver
{
    private const int MAX_CHANGES = 3;
    private const double START_TEMPERATURE = 2.0;
    private const double MIN_TEMPERATURE = 0.01;
    private const int NONE = -1;
    private const int RULE_PENALTY = -100;
    private const int NO_SOLUTION = -1;

    private readonly Random _random;
    private NightDef _night;
    private IReadOnlyList<Room> _rooms;
    private List<List<List<int>>> _bestStars;
    private List<List<List<Plate>>> _bestPlates;
    private List<List<int>> _scareChanges;

    public NightSolver(int seed)
    {
        _random = new Random(seed);
    }

    public HotelState Solve(NightDef night, int iterations, int restarts, int maxChanges = MAX_CHANGES)
    {
        _night = night;
        _rooms = new HotelState(night).Rooms;
        InitTables(maxChanges);

        for (int restart = 0; restart < restarts; restart++)
        {
            List<int> assignment = CreateRandomAssignment();
            int score = Evaluate(assignment, out List<int> changes);
            for (int i = 0; i < iterations && score < 0; i++)
            {
                List<int> next = Mutate(assignment);
                int nextScore = Evaluate(next, out List<int> nextChanges);
                double temperature = START_TEMPERATURE * (1.0 - (double)i / iterations) + MIN_TEMPERATURE;
                if (nextScore >= score || _random.NextDouble() < Math.Exp((nextScore - score) / temperature))
                {
                    assignment = next;
                    score = nextScore;
                    changes = nextChanges;
                }
            }

            if (score >= 0)
            {
                return Build(assignment, changes);
            }
        }

        return null;
    }

    // The most guests that can end Scared on a night that still meets its goals.
    // Ignores the light sleeper downgrade and the full floor bonus, so GameFlow also caps carried complaints.
    public int FindMaxScared(NightDef night, int iterations, int restarts)
    {
        _night = night;
        _rooms = new HotelState(night).Rooms;
        InitTables(MAX_CHANGES);
        InitScareChanges();
        int best = NO_SOLUTION;
        for (int restart = 0; restart < restarts; restart++)
        {
            List<int> assignment = CreateRandomAssignment();
            int score = EvaluateScared(assignment);
            best = Math.Max(best, score);
            for (int i = 0; i < iterations; i++)
            {
                List<int> next = Mutate(assignment);
                int nextScore = EvaluateScared(next);
                double temperature = START_TEMPERATURE * (1.0 - (double)i / iterations) + MIN_TEMPERATURE;
                if (nextScore >= score || _random.NextDouble() < Math.Exp((nextScore - score) / temperature))
                {
                    assignment = next;
                    score = nextScore;
                    best = Math.Max(best, score);
                }
            }
        }

        return best;
    }

    private void InitScareChanges()
    {
        _scareChanges = new List<List<int>>();
        foreach (GuestDef guest in _night.Guests)
        {
            List<int> byRoom = new List<int>();
            foreach (Room room in _rooms)
            {
                int fewest = NONE;
                foreach (Plate plate in EnumeratePlates(room))
                {
                    int changes = plate.CountDifferences(room.InitialPlate);
                    bool isScared = GuestScorer.GetResult(GuestScorer.Score(guest, plate)) == EStayResult.Scared;
                    if (isScared && changes <= MAX_CHANGES && (fewest == NONE || changes < fewest))
                    {
                        fewest = changes;
                    }
                }

                byRoom.Add(fewest);
            }

            _scareChanges.Add(byRoom);
        }
    }

    // Highest Scared count that still reaches the star and floor goals for this assignment, or NO_SOLUTION.
    private int EvaluateScared(List<int> assignment)
    {
        int screws = _night.Screws;
        int goal = _night.FloorGoal;
        int guests = _night.Guests.Count;
        int[,,,] best = new int[guests + 1, screws + 1, goal + 1, guests + 1];
        for (int g = 0; g <= guests; g++)
        {
            for (int s = 0; s <= screws; s++)
            {
                for (int f = 0; f <= goal; f++)
                {
                    for (int c = 0; c <= guests; c++)
                    {
                        best[g, s, f, c] = int.MinValue;
                    }
                }
            }
        }

        best[0, 0, 0, 0] = 0;
        for (int g = 0; g < guests; g++)
        {
            int room = assignment[g];
            bool isFourth = _rooms[room].IsFourthFloor;
            int scare = _scareChanges[g][room];
            for (int s = 0; s <= screws; s++)
            {
                for (int f = 0; f <= goal; f++)
                {
                    for (int c = 0; c <= g; c++)
                    {
                        int current = best[g, s, f, c];
                        if (current == int.MinValue)
                        {
                            continue;
                        }

                        for (int k = 0; k <= MAX_CHANGES && s + k <= screws; k++)
                        {
                            int stars = _bestStars[g][room][k];
                            if (stars == NONE)
                            {
                                continue;
                            }

                            int nextFloor = Math.Min(goal, f + (isFourth && stars >= 2 ? 1 : 0));
                            best[g + 1, s + k, nextFloor, c] = Math.Max(best[g + 1, s + k, nextFloor, c], current + stars);
                        }

                        if (scare != NONE && s + scare <= screws)
                        {
                            best[g + 1, s + scare, f, c + 1] = Math.Max(best[g + 1, s + scare, f, c + 1], current);
                        }
                    }
                }
            }
        }

        for (int c = guests; c >= 0; c--)
        {
            for (int s = 0; s <= screws; s++)
            {
                if (best[guests, s, goal, c] >= _night.StarGoal)
                {
                    return c;
                }
            }
        }

        return NO_SOLUTION;
    }

    private void InitTables(int maxChanges)
    {
        _bestStars = new List<List<List<int>>>();
        _bestPlates = new List<List<List<Plate>>>();
        foreach (GuestDef guest in _night.Guests)
        {
            List<List<int>> starsByRoom = new List<List<int>>();
            List<List<Plate>> platesByRoom = new List<List<Plate>>();
            foreach (Room room in _rooms)
            {
                List<int> stars = new List<int> { NONE, NONE, NONE, NONE };
                List<Plate> plates = new List<Plate> { room.InitialPlate, room.InitialPlate, room.InitialPlate, room.InitialPlate };
                foreach (Plate plate in EnumeratePlates(room))
                {
                    int changes = plate.CountDifferences(room.InitialPlate);
                    if (changes > maxChanges)
                    {
                        continue;
                    }

                    int value = GuestScorer.GetStars(GuestScorer.GetResult(GuestScorer.Score(guest, plate)));
                    for (int k = changes; k <= MAX_CHANGES; k++)
                    {
                        if (value > stars[k])
                        {
                            stars[k] = value;
                            plates[k] = plate;
                        }
                    }
                }

                starsByRoom.Add(stars);
                platesByRoom.Add(plates);
            }

            _bestStars.Add(starsByRoom);
            _bestPlates.Add(platesByRoom);
        }
    }

    private static IEnumerable<Plate> EnumeratePlates(Room room)
    {
        List<List<char>> options = new List<List<char>>();
        for (int position = 0; position < Plate.LENGTH; position++)
        {
            char initial = room.InitialPlate.GetChar(position);
            List<char> chars = new List<char> { initial };
            if (!(position == 0 && room.IsFirstCharLocked))
            {
                for (char digit = '0'; digit <= '9'; digit++)
                {
                    if (digit != initial)
                    {
                        chars.Add(digit);
                    }
                }
            }

            options.Add(chars);
        }

        foreach (char first in options[0])
        {
            foreach (char second in options[1])
            {
                foreach (char third in options[2])
                {
                    yield return new Plate(first, second, third);
                }
            }
        }
    }

    private List<int> CreateRandomAssignment()
    {
        List<int> rooms = new List<int>();
        for (int i = 0; i < _rooms.Count; i++)
        {
            rooms.Add(i);
        }

        for (int i = rooms.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (rooms[i], rooms[j]) = (rooms[j], rooms[i]);
        }

        return rooms;
    }

    private List<int> Mutate(List<int> assignment)
    {
        List<int> next = new List<int>(assignment);
        int a = _random.Next(_night.Guests.Count);
        int b = _random.Next(next.Count);
        (next[a], next[b]) = (next[b], next[a]);
        return next;
    }

    private int Evaluate(List<int> assignment, out List<int> changes)
    {
        int screws = _night.Screws;
        int goal = _night.FloorGoal;
        int guests = _night.Guests.Count;
        int[,,] best = new int[guests + 1, screws + 1, goal + 1];
        int[,,] choice = new int[guests + 1, screws + 1, goal + 1];
        for (int g = 0; g <= guests; g++)
        {
            for (int s = 0; s <= screws; s++)
            {
                for (int f = 0; f <= goal; f++)
                {
                    best[g, s, f] = int.MinValue;
                }
            }
        }

        best[0, 0, 0] = 0;
        for (int g = 0; g < guests; g++)
        {
            int room = assignment[g];
            bool isFourth = _rooms[room].IsFourthFloor;
            for (int s = 0; s <= screws; s++)
            {
                for (int f = 0; f <= goal; f++)
                {
                    if (best[g, s, f] == int.MinValue)
                    {
                        continue;
                    }

                    for (int k = 0; k <= MAX_CHANGES && s + k <= screws; k++)
                    {
                        int stars = _bestStars[g][room][k];
                        if (stars == NONE)
                        {
                            continue;
                        }

                        int nextFloor = Math.Min(goal, f + (isFourth && stars >= 2 ? 1 : 0));
                        int value = best[g, s, f] + stars;
                        if (value > best[g + 1, s + k, nextFloor])
                        {
                            best[g + 1, s + k, nextFloor] = value;
                            choice[g + 1, s + k, nextFloor] = k * 10000 + s * 100 + f;
                        }
                    }
                }
            }
        }

        int bestScrews = 0;
        for (int s = 1; s <= screws; s++)
        {
            if (best[guests, s, goal] > best[guests, bestScrews, goal])
            {
                bestScrews = s;
            }
        }

        changes = new List<int>(new int[guests]);
        int total = best[guests, bestScrews, goal];
        if (total == int.MinValue)
        {
            return -1000;
        }

        int screwsLeft = bestScrews;
        int floorLeft = goal;
        for (int g = guests; g > 0; g--)
        {
            int packed = choice[g, screwsLeft, floorLeft];
            changes[g - 1] = packed / 10000;
            screwsLeft = packed / 100 % 100;
            floorLeft = packed % 100;
        }

        total -= GetSleeperLoss(assignment, changes, out bool isFloorGoalLost);
        if (isFloorGoalLost)
        {
            return RULE_PENALTY + total - _night.StarGoal;
        }

        if (!IsDistinct(assignment, changes))
        {
            return RULE_PENALTY + total - _night.StarGoal;
        }

        return total - _night.StarGoal;
    }

    private int GetSleeperLoss(List<int> assignment, List<int> changes, out bool isFloorGoalLost)
    {
        isFloorGoalLost = false;
        int loss = 0;
        for (int g = 0; g < _night.Guests.Count; g++)
        {
            if (_night.Guests[g].GuestType != EGuestType.Sleeper)
            {
                continue;
            }

            Room room = _rooms[assignment[g]];
            int stars = _bestStars[g][assignment[g]][changes[g]];
            int scaredNeighbors = 0;
            for (int other = 0; other < _night.Guests.Count; other++)
            {
                Room otherRoom = _rooms[assignment[other]];
                bool isNeighbor = otherRoom.Floor == room.Floor && Math.Abs(otherRoom.Door - room.Door) == 1;
                if (isNeighbor && _bestStars[other][assignment[other]][changes[other]] == 0)
                {
                    scaredNeighbors++;
                }
            }

            int downgraded = Math.Max(0, stars - scaredNeighbors);
            loss += stars - downgraded;
            if (room.IsFourthFloor && stars >= 2 && downgraded < 2)
            {
                isFloorGoalLost = true;
            }
        }

        return loss;
    }

    private bool IsDistinct(List<int> assignment, List<int> changes)
    {
        List<Plate> plates = new List<Plate>();
        foreach (Room room in _rooms)
        {
            plates.Add(room.InitialPlate);
        }

        for (int g = 0; g < assignment.Count && g < changes.Count; g++)
        {
            plates[assignment[g]] = _bestPlates[g][assignment[g]][changes[g]];
        }

        for (int i = 0; i < plates.Count; i++)
        {
            for (int j = i + 1; j < plates.Count; j++)
            {
                if (plates[i].Equals(plates[j]))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private HotelState Build(List<int> assignment, List<int> changes)
    {
        HotelState state = new HotelState(_night);
        // A plate can be blocked by another room's number until that room changes, so keep applying digits until nothing else can change.
        bool isChanged = true;
        while (isChanged)
        {
            isChanged = false;
            for (int g = 0; g < _night.Guests.Count; g++)
            {
                int room = assignment[g];
                Plate target = _bestPlates[g][room][changes[g]];
                for (int position = 0; position < Plate.LENGTH; position++)
                {
                    char digit = target.GetChar(position);
                    if (state.Rooms[room].CurrentPlate.GetChar(position) != digit && state.TrySetDigit(room, position, digit))
                    {
                        isChanged = true;
                    }
                }
            }
        }

        for (int g = 0; g < _night.Guests.Count; g++)
        {
            state.TryCheckIn(assignment[g]);
        }

        return state;
    }
}
