using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class NightSequence : MonoBehaviour
{
    private const float DARK_SECONDS = 0.6f;
    private const float GROUP_SECONDS = 0.8f;
    private const float END_SECONDS = 0.8f;

    private static readonly List<EStayResult> REVEAL_ORDER = new List<EStayResult> { EStayResult.Scared, EStayResult.Calm, EStayResult.Lucky, EStayResult.Jackpot };

    private readonly List<GuestStay> _stays = new List<GuestStay>();
    private HotelView _hotelView;
    private CancellationToken _destroyToken;

    private void Awake()
    {
        _hotelView = GetComponent<HotelView>();
        _destroyToken = this.GetCancellationTokenOnDestroy();
    }

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    private void HandleState(EGameState state)
    {
        if (state == EGameState.NightReveal)
        {
            RevealAsync().Forget();
            return;
        }

        if (state == EGameState.Planning)
        {
            _hotelView.SetNightMode(false);
        }
    }

    private async UniTaskVoid RevealAsync()
    {
        GameFlow flow = GameFlow.Instance;
        _stays.Clear();
        _stays.AddRange(flow.LastResult.Stays);
        _stays.Sort((left, right) => left.RoomIndex.CompareTo(right.RoomIndex));

        _hotelView.SetNightMode(true);
        await UniTask.Delay(TimeSpan.FromSeconds(DARK_SECONDS), cancellationToken: _destroyToken);
        foreach (EStayResult result in REVEAL_ORDER)
        {
            bool hasGroup = false;
            foreach (GuestStay stay in _stays)
            {
                if (stay.Result == result)
                {
                    _hotelView.ShowStayResult(stay);
                    hasGroup = true;
                }
            }

            if (!hasGroup)
            {
                continue;
            }

            AudioDirector.Instance.PlayResult(result);
            await UniTask.Delay(TimeSpan.FromSeconds(GROUP_SECONDS), cancellationToken: _destroyToken);
        }

        foreach (int floor in flow.LastResult.FullFloors)
        {
            _hotelView.CelebrateFloor(floor);
            AudioDirector.Instance.PlayResult(EStayResult.Jackpot);
            await UniTask.Delay(TimeSpan.FromSeconds(GROUP_SECONDS), cancellationToken: _destroyToken);
        }

        await UniTask.Delay(TimeSpan.FromSeconds(END_SECONDS), cancellationToken: _destroyToken);
        flow.ShowResult();
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
