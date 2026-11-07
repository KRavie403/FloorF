using System;
using System.Collections.Generic;

public class GuestWatch
{
    private const int NONE = -1;
    private const double MIN_JITTER = 0.7;
    private const double JITTER_RANGE = 0.6;
    private const float RETRY_SECONDS = 1f;

    private readonly HotelState _state;
    private readonly Random _random;
    private readonly List<float> _awakeTimers = new List<float>();
    private readonly List<int> _peekRooms = new List<int>();
    private readonly List<bool> _isPeekOpens = new List<bool>();
    private readonly List<float> _peekTimers = new List<float>();
    private readonly List<float> _nextPeekTimers = new List<float>();
    private readonly List<int> _candidates = new List<int>();

    public GuestWatch(HotelState state, int seed)
    {
        _state = state;
        _random = new Random(seed);
        for (int i = 0; i < state.Rooms.Count; i++)
        {
            _awakeTimers.Add(0f);
        }

        for (int floor = 0; floor < HotelConstants.FLOOR_COUNT; floor++)
        {
            _peekRooms.Add(NONE);
            _isPeekOpens.Add(false);
            _peekTimers.Add(0f);
            _nextPeekTimers.Add(GetInterval());
        }
    }

    private NightDef Night => _state.Night;

    public void OnCheckIn(int roomIndex)
    {
        _awakeTimers[roomIndex] = Night.AwakeSeconds;
    }

    public void Tick(float seconds)
    {
        for (int i = 0; i < _awakeTimers.Count; i++)
        {
            _awakeTimers[i] = Math.Max(0f, _awakeTimers[i] - seconds);
        }

        for (int floor = 0; floor < HotelConstants.FLOOR_COUNT; floor++)
        {
            TickFloor(floor, seconds);
        }
    }

    public bool IsAwake(int roomIndex)
    {
        return _awakeTimers[roomIndex] > 0f || IsPeeking(roomIndex);
    }

    public bool CanTouch(int roomIndex)
    {
        return _awakeTimers[roomIndex] <= 0f;
    }

    public bool IsWarning(int roomIndex)
    {
        int floor = GetFloorIndex(roomIndex);
        return _peekRooms[floor] == roomIndex && !_isPeekOpens[floor];
    }

    public bool IsPeeking(int roomIndex)
    {
        int floor = GetFloorIndex(roomIndex);
        return _peekRooms[floor] == roomIndex && _isPeekOpens[floor];
    }

    public bool IsFloorWatched(int floor)
    {
        int index = floor - 1;
        return _peekRooms[index] != NONE && _isPeekOpens[index];
    }

    public bool IsCatching(int roomIndex)
    {
        return IsPeeking(roomIndex);
    }

    public int GetPeekRoom(int floor)
    {
        return IsFloorWatched(floor) ? _peekRooms[floor - 1] : NONE;
    }

    private void TickFloor(int floor, float seconds)
    {
        if (_peekRooms[floor] != NONE)
        {
            _peekTimers[floor] -= seconds;
            if (_peekTimers[floor] > 0f)
            {
                return;
            }

            if (!_isPeekOpens[floor])
            {
                _isPeekOpens[floor] = true;
                _peekTimers[floor] = Night.PeekSeconds;
                return;
            }

            _peekRooms[floor] = NONE;
            _isPeekOpens[floor] = false;
            _nextPeekTimers[floor] = GetInterval();
            return;
        }

        _nextPeekTimers[floor] -= seconds;
        if (_nextPeekTimers[floor] > 0f)
        {
            return;
        }

        int room = PickSleepingGuest(floor + 1);
        if (room == NONE)
        {
            _nextPeekTimers[floor] = RETRY_SECONDS;
            return;
        }

        _peekRooms[floor] = room;
        _isPeekOpens[floor] = false;
        _peekTimers[floor] = Night.PeekWarningSeconds;
    }

    private int PickSleepingGuest(int floor)
    {
        _candidates.Clear();
        for (int i = 0; i < _state.Rooms.Count; i++)
        {
            if (_state.Rooms[i].Floor == floor && _state.IsOccupied(i) && _awakeTimers[i] <= 0f)
            {
                _candidates.Add(i);
            }
        }

        return _candidates.Count == 0 ? NONE : _candidates[_random.Next(_candidates.Count)];
    }

    private int GetFloorIndex(int roomIndex)
    {
        return _state.Rooms[roomIndex].Floor - 1;
    }

    private float GetInterval()
    {
        return (float)(Night.PeekIntervalSeconds * (MIN_JITTER + _random.NextDouble() * JITTER_RANGE));
    }
}
