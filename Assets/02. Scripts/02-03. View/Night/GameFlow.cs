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

    private const int FOURTH_FLOOR_NIGHT = 4;

    [Header("Project")]
    [SerializeField]
    private TextAsset _nightsJson;

    private List<NightDef> _nights = new List<NightDef>();
    private int _nightIndex;

    public HotelState State { get; private set; }
    public NightDef Night => State.Night;
    public int? Fortune { get; private set; }
    public int Belief { get; private set; }
    public EGameState CurrentState { get; private set; }
    public NightResult LastResult { get; private set; }
    public bool IsLastNight => _nightIndex >= _nights.Count - 1;
    public int NightNumber => _nightIndex + 1;
    public int NightCount => _nights.Count;
    public bool IsPlanning => CurrentState == EGameState.Planning;
    public string NightLabel => Night.Id == FOURTH_FLOOR_NIGHT ? "F" : Night.Id.ToString();

    protected override void Awake()
    {
        base.Awake();
        InitNights();
    }

    private void Start()
    {
        StartNight(0);
    }

    public bool TryAssign(int guestIndex, int roomIndex)
    {
        return IsPlanning && Apply(State.TryAssign(guestIndex, roomIndex));
    }

    public bool TryUnassign(int guestIndex)
    {
        return IsPlanning && Apply(State.TryUnassign(guestIndex));
    }

    public bool TrySetDigit(int roomIndex, int position, char digit)
    {
        if (!IsPlanning)
        {
            return false;
        }

        if (State.Rooms[roomIndex].CurrentPlate.GetChar(position) == digit)
        {
            return false;
        }

        if (Apply(State.TrySetDigit(roomIndex, position, digit)))
        {
            return true;
        }

        OnMessage?.Invoke("No screwdrivers left. Put a digit back to get one.");
        return false;
    }

    public void Undo()
    {
        if (IsPlanning)
        {
            Apply(State.TryUndo());
        }
    }

    public void ResetNight()
    {
        if (!IsPlanning)
        {
            return;
        }

        State.ResetNight();
        OnHotelChanged?.Invoke();
    }

    public void RequestDigitPick(int roomIndex, int position, Vector2 screenPosition)
    {
        if (!IsPlanning || roomIndex < 0)
        {
            return;
        }

        if (position == 0 && State.Rooms[roomIndex].IsFirstCharLocked)
        {
            OnMessage?.Invoke("The 4 stays tonight.");
            return;
        }

        OnDigitPickRequested?.Invoke(roomIndex, position, screenPosition);
    }

    public int GetPreviewStars(int guestIndex, int roomIndex)
    {
        int score = GuestScorer.Score(Night.Guests[guestIndex], State.Rooms[roomIndex].CurrentPlate, Fortune);
        return GuestScorer.GetStars(GuestScorer.GetResult(score));
    }

    public void LightsOut()
    {
        if (!IsPlanning || !State.IsAllAssigned)
        {
            return;
        }

        LastResult = NightResolver.Resolve(State, Fortune);
        SetState(EGameState.NightReveal);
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

    public void Retry()
    {
        StartNight(_nightIndex);
    }

    public void NextNight()
    {
        if (IsLastNight)
        {
            SetState(EGameState.Ending);
            return;
        }

        StartNight(_nightIndex + 1);
    }

    public void Restart()
    {
        Belief = 0;
        StartNight(0);
    }

    private void InitNights()
    {
        _nights = NightDataLoader.Parse(_nightsJson.text).Nights;
    }

    private void StartNight(int index)
    {
        _nightIndex = index;
        State = new HotelState(_nights[index]);
        Fortune = PickFortune(State.Night);
        LastResult = null;
        SetState(EGameState.Planning);
        OnNightStarted?.Invoke();
        OnHotelChanged?.Invoke();
    }

    private int? PickFortune(NightDef night)
    {
        if (night.FortuneCandidates.Count == 0)
        {
            return null;
        }

        return night.FortuneCandidates[UnityEngine.Random.Range(0, night.FortuneCandidates.Count)];
    }

    private bool Apply(bool isChanged)
    {
        if (isChanged)
        {
            OnHotelChanged?.Invoke();
        }

        return isChanged;
    }

    private void SetState(EGameState state)
    {
        CurrentState = state;
        OnStateChanged?.Invoke(state);
    }
}
