using System;
using System.Collections.Generic;
using UnityEngine;

public class GameFlow : MonoBehaviourSingleton<GameFlow>
{
    public Action OnNightStarted;
    public Action OnHotelChanged;
    public Action<EGameState> OnStateChanged;
    public Action<string> OnMessage;
    public Action<int, int, Vector2> OnDigitPickRequested;
    public Action<int> OnCaught;
    public Action<int> OnCheckedIn;
    public Action<int> OnUnscrewStarted;
    public Action<int, int, char> OnDigitChanged;
    public Action<int> OnNearMiss;
    public Action<bool> OnUnscrewHeldChanged;

    private const int NO_ROOM = -1;

    [Header("Project")]
    [SerializeField]
    private TextAsset _nightsJson;

    private List<NightDef> _nights = new List<NightDef>();
    private int _nightIndex;
    private int _unscrewPosition;
    private char _unscrewDigit;
    private float _unscrewElapsed;
    // Scared guests from the last finished night complain when the next night starts.
    private int _startingComplaints;
    private bool _isUnscrewHeld;

    public HotelState State { get; private set; }
    public GuestWatch Watch { get; private set; }
    public NightDef Night => State.Night;
    public int Belief { get; private set; }
    public int Suspensions { get; private set; }
    public bool IsReopening { get; private set; }
    public EGameState CurrentState { get; private set; }
    public NightResult LastResult { get; private set; }
    public bool IsLastNight => _nightIndex >= _nights.Count - 1;
    public bool IsPlanning => CurrentState == EGameState.Planning;
    public string NightLabel => Night.Id.ToString();
    public int UnscrewRoom { get; private set; } = NO_ROOM;
    public bool IsUnscrewHeld => _isUnscrewHeld;
    public float UnscrewProgress => UnscrewRoom == NO_ROOM ? 0f : _unscrewElapsed / Night.UnscrewSeconds;

    protected override void Awake()
    {
        base.Awake();
        InitNights();
    }

    private void Start()
    {
        StartNight(0, EGameState.Title);
    }

    private void Update()
    {
        if (!IsPlanning)
        {
            return;
        }

        Watch.Tick(Time.deltaTime);
        if (UnscrewRoom != NO_ROOM)
        {
            TickUnscrew(Time.deltaTime);
        }
    }

    public bool TryCheckIn(int roomIndex)
    {
        if (!IsPlanning || roomIndex == UnscrewRoom)
        {
            return false;
        }

        int jackpots = State.JackpotCount;
        if (!State.TryCheckIn(roomIndex))
        {
            return false;
        }

        Watch.OnCheckIn(roomIndex);
        OnCheckedIn?.Invoke(roomIndex);

        if (State.JackpotCount > jackpots)
        {
            OnMessage?.Invoke(Localization.Get("message.jackpot"));
        }

        OnHotelChanged?.Invoke();
        return true;
    }

    public void CloseNight()
    {
        if (!IsPlanning || !State.IsAllCheckedIn)
        {
            return;
        }

        CancelUnscrew();
        LastResult = NightResolver.Evaluate(State);
        SetState(EGameState.NightReveal);
    }

    public void RequestDigitPick(int roomIndex, int position, Vector2 screenPosition)
    {
        if (!IsPlanning || roomIndex < 0)
        {
            return;
        }

        if (position == 0 && State.Rooms[roomIndex].IsFirstCharLocked)
        {
            OnMessage?.Invoke(Localization.Get("message.four_stays"));
            return;
        }

        if (UnscrewRoom != NO_ROOM)
        {
            OnMessage?.Invoke(Localization.Get("message.one_plate"));
            return;
        }

        if (!Watch.CanTouch(roomIndex))
        {
            OnMessage?.Invoke(Localization.Get("message.awake"));
            return;
        }

        OnDigitPickRequested?.Invoke(roomIndex, position, screenPosition);
    }

    public void StartUnscrew(int roomIndex, int position, char digit)
    {
        if (!IsPlanning || UnscrewRoom != NO_ROOM || State.Rooms[roomIndex].CurrentPlate.GetChar(position) == digit)
        {
            return;
        }

        if (!Watch.CanTouch(roomIndex))
        {
            OnMessage?.Invoke(Localization.Get("message.awake"));
            return;
        }

        if (State.IsTaken(roomIndex, position, digit))
        {
            OnMessage?.Invoke(Localization.Get("message.duplicate"));
            return;
        }

        if (!State.CanSetDigit(roomIndex, position, digit))
        {
            OnMessage?.Invoke(Localization.Get("message.no_screws"));
            return;
        }

        UnscrewRoom = roomIndex;
        _unscrewPosition = position;
        _unscrewDigit = digit;
        _unscrewElapsed = 0f;
        SetHeld(false);
        OnHotelChanged?.Invoke();
    }

    // The screw only turns while the player holds the plate being changed.
    public void SetUnscrewHeld(int roomIndex, bool isHeld)
    {
        if (!IsPlanning || roomIndex != UnscrewRoom || isHeld == _isUnscrewHeld)
        {
            return;
        }

        SetHeld(isHeld);
        if (isHeld)
        {
            OnUnscrewStarted?.Invoke(roomIndex);
        }
    }

    public int GetPreviewStars(int guestIndex, int roomIndex)
    {
        int score = GuestScorer.Score(Night.Guests[guestIndex], State.Rooms[roomIndex].CurrentPlate);
        return GuestScorer.GetStars(GuestScorer.GetResult(score));
    }

    public void ShowResult()
    {
        if (CurrentState != EGameState.NightReveal)
        {
            return;
        }

        if (LastResult.IsSuccess)
        {
            Belief += LastResult.FloorLuckyCount;
        }

        SetState(EGameState.NightResult);
    }

    public void StartOpening()
    {
        if (CurrentState == EGameState.Title)
        {
            SetState(EGameState.Opening);
        }
    }

    public void FinishOpening()
    {
        if (CurrentState == EGameState.Opening)
        {
            SetState(EGameState.Planning);
        }
    }

    public void Retry()
    {
        bool isReopening = !(LastResult is null) && LastResult.IsCaught;
        StartNight(_nightIndex, EGameState.Planning, isReopening);
    }

    public void NextNight()
    {
        if (IsLastNight)
        {
            SetState(EGameState.Ending);
            return;
        }

        _startingComplaints = LastResult.ScaredCount;
        StartNight(_nightIndex + 1, EGameState.Planning);
    }

    public void ReturnToTitle()
    {
        _startingComplaints = 0;
        Belief = 0;
        Suspensions = 0;
        StartNight(0, EGameState.Title);
    }

    public void Restart()
    {
        _startingComplaints = 0;
        Belief = 0;
        Suspensions = 0;
        StartNight(0, EGameState.Planning);
    }

#if UNITY_EDITOR
    public int NightCount => _nights.Count;

    public void DebugJumpToNight(int index, int belief)
    {
        _startingComplaints = 0;
        Belief = belief;
        Suspensions = 0;
        StartNight(Mathf.Clamp(index, 0, _nights.Count - 1), EGameState.Planning);
    }

    public void DebugJumpToEnding(int belief)
    {
        Belief = belief;
        StartNight(_nights.Count - 1, EGameState.Ending);
    }

#endif
    private void InitNights()
    {
        _nights = NightDataLoader.Parse(_nightsJson.text).Nights;
    }

    private void StartNight(int index, EGameState state, bool isReopening = false)
    {
        _nightIndex = index;
        IsReopening = isReopening;
        // Never start a night already at its limit, even if the data check missed a case.
        int complaints = Mathf.Min(_startingComplaints, Mathf.Max(0, _nights[index].StrikeLimit - 1));
        State = new HotelState(_nights[index], complaints);
        Watch = new GuestWatch(State, UnityEngine.Random.Range(0, int.MaxValue));
        UnscrewRoom = NO_ROOM;
        LastResult = null;
        SetState(state);
        OnNightStarted?.Invoke();
        OnHotelChanged?.Invoke();
    }

    private void TickUnscrew(float seconds)
    {
        if (!_isUnscrewHeld)
        {
            return;
        }

        int roomIndex = UnscrewRoom;
        if (Watch.IsCatching(roomIndex))
        {
            CancelUnscrew();
            State.AddStrike();
            OnCaught?.Invoke(roomIndex);
            OnMessage?.Invoke(Localization.Format("message.caught", State.Strikes, Night.StrikeLimit));
            OnHotelChanged?.Invoke();
            if (State.IsCaught)
            {
                Suspensions++;
                LastResult = NightResolver.Evaluate(State);
                SetState(EGameState.NightResult);
            }

            return;
        }

        _unscrewElapsed += seconds;
        if (_unscrewElapsed < Night.UnscrewSeconds)
        {
            return;
        }

        bool isNearMiss = Watch.IsWarning(roomIndex);
        CancelUnscrew();
        if (State.TrySetDigit(roomIndex, _unscrewPosition, _unscrewDigit))
        {
            OnDigitChanged?.Invoke(roomIndex, _unscrewPosition, _unscrewDigit);
            if (isNearMiss)
            {
                OnNearMiss?.Invoke(roomIndex);
            }
        }

        OnHotelChanged?.Invoke();
    }

    private void CancelUnscrew()
    {
        UnscrewRoom = NO_ROOM;
        _unscrewElapsed = 0f;
        SetHeld(false);
    }

    private void SetHeld(bool isHeld)
    {
        if (isHeld == _isUnscrewHeld)
        {
            return;
        }

        _isUnscrewHeld = isHeld;
        OnUnscrewHeldChanged?.Invoke(isHeld);
    }

    private void SetState(EGameState state)
    {
        CurrentState = state;
        OnStateChanged?.Invoke(state);
    }
}
