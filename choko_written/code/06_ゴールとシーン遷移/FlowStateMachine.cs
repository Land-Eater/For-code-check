// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: クリア後にカカオを移動する呼び出しへの追加対応。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Boss/FlowStateMachine.cs
// 帰属行: 12 / 194（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System;
using Boss.Climb;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UniRx;
using UnityEngine;
using VContainer.Unity;
//------ Land-Eater BEGIN (original lines 8-8) ------
using Goal;
//------ Land-Eater END ------

namespace Boss
{
    public struct StartEvent { }
    public struct StartEndEvent { }
    public struct Phase1EndEvent { }
    public struct Interval1EndEvent { }
    public struct ClimbEndEvent { }
    public struct Phase2EndEvent { }
    public struct ClearEndEvent { }

    public enum FlowState
    {
        Init,
        Start,
        Phase1,
        Interval1,
        Climb,
        Phase2,
        Clear,
        ClearEnd
    }

    public class FlowStateMachine : IStartable, IDisposable
    {
        private readonly IBossModel _model;
        private readonly ISubscriber<StartEvent> _startSubscriber;
        private readonly ISubscriber<StartEndEvent> _startEndSubscriber;
        private readonly ISubscriber<Phase1EndEvent> _phase1EndSubscriber;
        private readonly ISubscriber<Interval1EndEvent> _interval1EndSubscriber;
        private readonly ISubscriber<ClimbEndEvent> _climbEndSubscriber;
        private readonly ISubscriber<Phase2EndEvent> _phase2EndSubscriber;
        private readonly ISubscriber<ClearEndEvent> _clearEndSubscriber;

        private readonly BossStateMachine _bossStateMachine;
        private readonly IBossCameraController _bossCamera;
        private readonly ClimbFloorRegistry _climbFloorRegistry;

        private readonly CompositeDisposable _compositeDisposable = new();

        private FlowState _currentState = FlowState.Init;
//------ Land-Eater BEGIN (original lines 50-51) ------
        
        private readonly GoalCacaoBreakPresenter _goalCacao;
//------ Land-Eater END ------

        public FlowStateMachine(
            IBossModel model,
            BossStateMachine bossStateMachine,
            ISubscriber<StartEvent> startSubscriber,
            ISubscriber<StartEndEvent> startEndSubscriber,
            ISubscriber<Phase1EndEvent> phase1EndSubscriber,
            ISubscriber<Interval1EndEvent> interval1EndSubscriber,
            ISubscriber<ClimbEndEvent> climbEndSubscriber,
            ISubscriber<Phase2EndEvent> phase2EndSubscriber,
            ISubscriber<ClearEndEvent> clearEndSubscriber,
            IBossCameraController bossCamera,
//------ Land-Eater BEGIN (original lines 64-65) ------
            ClimbFloorRegistry climbFloorRegistry,
            GoalCacaoBreakPresenter goalCacao)
//------ Land-Eater END ------
        {
            _model = model;
            _bossStateMachine = bossStateMachine;
            _startSubscriber = startSubscriber;
            _startEndSubscriber = startEndSubscriber;
            _phase1EndSubscriber = phase1EndSubscriber;
            _interval1EndSubscriber = interval1EndSubscriber;
            _climbEndSubscriber = climbEndSubscriber;
            _phase2EndSubscriber = phase2EndSubscriber;
            _clearEndSubscriber = clearEndSubscriber;
            _bossCamera = bossCamera;
            _climbFloorRegistry = climbFloorRegistry;
//------ Land-Eater BEGIN (original lines 78-78) ------
            _goalCacao = goalCacao;
//------ Land-Eater END ------
        }

        void IStartable.Start()
        {
            Bind();
            OnInit();
        }

        private void Bind()
        {
            _startSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Init)
                .Subscribe(_ => OnStart())
                .AddTo(_compositeDisposable);

            _startEndSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Start)
                .Subscribe(_ => OnStartEnd())
                .AddTo(_compositeDisposable);

            _phase1EndSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Phase1)
                .Subscribe(_ => OnPhase1End())
                .AddTo(_compositeDisposable);

            _interval1EndSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Interval1)
                .Subscribe(_ => OnInterval1End())
                .AddTo(_compositeDisposable);

            _climbEndSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Climb)
                .Subscribe(_ => OnClimbEnd())
                .AddTo(_compositeDisposable);

            _phase2EndSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Phase2)
                .Subscribe(_ => OnClear())
                .AddTo(_compositeDisposable);

            _clearEndSubscriber
                .AsObservable()
                .Where(_ => _currentState == FlowState.Clear)
                .Subscribe(_ => OnClearEnd())
                .AddTo(_compositeDisposable);
        }

        private void OnInit()
        {
            _currentState = FlowState.Init;
            _bossCamera.SetPlayerCamera();
            _climbFloorRegistry.Register();
            _bossStateMachine.ChangeState(BossStateId.Idle);
            Debug.Log("Init");
        }

        private void OnStart()
        {
            _currentState = FlowState.Start;
            _bossCamera.SetBossFixedCamera();
            _bossStateMachine.ChangeState(BossStateId.Start);
        }

        private void OnStartEnd()
        {
            _currentState = FlowState.Phase1;
            _bossStateMachine.ChangeState(BossStateId.AttackInterval);
//------ Land-Eater BEGIN (original lines 152-152) ------
            
//------ Land-Eater END ------
        }

        private void OnPhase1End()
        {
            _currentState = FlowState.Interval1;
            _bossStateMachine.ChangeState(BossStateId.Interval1);
        }

        // Interval1 が終わったら Climb に移行します。
        private void OnInterval1End()
        {
            _currentState = FlowState.Climb;
            _bossCamera.StartSplineMove();
            _climbFloorRegistry.Appear().Forget();
            _bossStateMachine.ChangeState(BossStateId.Climb);
        }

        private void OnClimbEnd()
        {
            _currentState = FlowState.Phase2;
            _model.ChangeToPhase2();
            _bossStateMachine.ChangeState(BossStateId.AttackInterval);
        }

//------ Land-Eater BEGIN (original lines 177-179) ------
        private void OnClear()
        {
            _currentState = FlowState.Clear;
//------ Land-Eater END ------
            _bossStateMachine.ChangeState(BossStateId.Dead);
        }

        private void OnClearEnd()
        {
//------ Land-Eater BEGIN (original lines 185-185) ------
            _goalCacao.MoveGoalCacao();
//------ Land-Eater END ------
            AudioManager.I.PlaySe(SeId.CacaoFall);
//------ Land-Eater BEGIN (original lines 187-187) ------
        }
//------ Land-Eater END ------
        
        public void Dispose()
        {
            _compositeDisposable.Dispose();
        }
    }
}
