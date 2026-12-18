// ============================================================
// 機能: 既存の構成・進行への接続
// このファイルの役割: IsSwitchActivatedで接触直後に進行する追加条件を確認。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 287 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/StartScene/StartSceneController.cs
// 帰属行: 17 / 304（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が20/304（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections;
using System.Collections.Generic;
using player;
using QFramework;
using QFrameworks.Dialogue;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QFrameworks.StartScene
{
    public enum StartScenePhase
    {
        Initializing, Monologue, Falling, FallDialogue, WaitingForSwitch,
        ReleasingIris, EncounterDialogue, Completed, Cancelled
    }

    /// <summary>Coordinates the opening without changing Player, DialogueSystem or FootSwitch.</summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(250)]
    public sealed class StartSceneController : MonoBehaviour, IController
    {
        [Header("Opening dialogues")]
        [SerializeField] private DialogueData _monologue;
        [SerializeField] private DialogueData _fallDialogue;
        [SerializeField] private DialogueData _encounterDialogue;
        [SerializeField, Min(0f)] private float _dialogueExitDelay = 0.5f;

        [Header("Scene presentation")]
        [SerializeField] private Transform _fallStartPoint;
        [SerializeField] private Transform _landingPoint;
        [SerializeField] private FootSwitchRoot _footSwitch;
        [SerializeField] private StartSceneIrisView _irisView;
        [SerializeField] private CursorData _normalCursor;
//------ 私の担当範囲 BEGIN ------
        [SerializeField, Tooltip("ONの場合、FootSwitchに触れてONになった時点で演出を進めます。OFFの場合は従来の完全押下判定を使用します。")]
        private bool _triggerImmediatelyOnSwitchContact = true;
//------ 私の担当範囲 END ------
        [SerializeField, Min(0f)] private float _pressCompletionDelay = 0.2f;

        // A distinct owner avoids releasing the pause held by Dialogue or SettingsMenu.
        private const PauseReason OpeningPause = (PauseReason)140701;
        private readonly List<(Behaviour component, bool enabled)> _suspended = new();
        private readonly List<(Renderer renderer, bool hidden)> _renderers = new();
//------ 私の担当範囲 BEGIN ------
        private PlayerToUnityBridge _player;
//------ 私の担当範囲 END ------
        private PlayerPhysics _physics;
        private Rigidbody2D _body;
        private Camera _camera;
        private PlayerModel _playerModel;
        private DialogueModel _dialogueModel;
        private Canvas _dialogueCanvas;
        private StartSceneMonologueBackgroundView _monologueBackground;
        private RenderMode _canvasMode;
        private Camera _canvasCamera;
        private int _canvasOrder;
        private bool _playerEnabled;
        private bool _physicsEnabled;
        private bool _simulation;
        private bool _cursorWasVisible;
        private bool _captured;
        private float _pressedElapsed;
        private Coroutine _sequence;

        public StartScenePhase Phase { get; private set; } = StartScenePhase.Initializing;
        public bool HasCompleted => Phase == StartScenePhase.Completed;
        public bool IsPlaying => _captured && !HasCompleted;
        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void Awake()
        {
//------ 私の担当範囲 BEGIN ------
            foreach (var candidate in FindObjectsByType<PlayerToUnityBridge>(FindObjectsSortMode.None))
//------ 私の担当範囲 END ------
                if (candidate.CompareTag("Player")) { _player = candidate; break; }
            _camera = Camera.main;
            var dialogueUI = FindFirstObjectByType<DialogueController>();
            _dialogueCanvas = dialogueUI != null ? dialogueUI.GetComponentInParent<Canvas>() : null;
            if (_dialogueCanvas == null && dialogueUI != null && dialogueUI.transform.parent != null)
                foreach (var canvas in dialogueUI.transform.parent.GetComponentsInChildren<Canvas>(true))
                    if (canvas.name == "DialogueCanvas") { _dialogueCanvas = canvas; break; }
            if (_player != null)
            {
                _physics = _player.GetComponent<PlayerPhysics>();
                _body = _player.GetComponent<Rigidbody2D>();
            }
            if (_player == null || _physics == null || _body == null || _camera == null ||
                dialogueUI == null || !dialogueUI.isActiveAndEnabled || _dialogueCanvas == null ||
                _fallStartPoint == null || _landingPoint == null || _footSwitch == null ||
                _irisView == null || !_irisView.IsConfigured || _normalCursor == null ||
                !HasLines(_monologue) || !HasLines(_fallDialogue) || !HasLines(_encounterDialogue))
            {
                Debug.LogError("StartSceneController: Player、DialogueSystem、落下地点、FootSwitch、Iris、会話SOの設定を確認してください。", this);
                enabled = false;
                return;
            }
            _playerModel = this.GetModel<PlayerModel>();
            _dialogueModel = this.GetModel<DialogueModel>();
            Capture();
        }

        private static bool HasLines(DialogueData data) => data != null && data.LineCount > 0;

        private void Capture()
        {
            _captured = true;
            _playerEnabled = _player.enabled;
            _physicsEnabled = _physics.enabled;
            _simulation = _body.simulated;
            _cursorWasVisible = Cursor.visible;
            _canvasMode = _dialogueCanvas.renderMode;
            _canvasCamera = _dialogueCanvas.worldCamera;
            _canvasOrder = _dialogueCanvas.sortingOrder;
            // Both canvases use overlay mode, so dialogue remains above the black iris.
            _dialogueCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _dialogueCanvas.sortingOrder = 201;
            foreach (var view in FindObjectsByType<MouseView>(FindObjectsSortMode.None)) Suspend(view);
            foreach (var input in FindObjectsByType<ClipBoardInput>(FindObjectsSortMode.None)) Suspend(input);
            Suspend(_player.GetComponent<PlayerDamageReceiver>());
            Suspend(_player.GetComponent<PlayerRespawnController>());
            HideRenderers(_player.gameObject);
            foreach (var follower in FindObjectsByType<FollowPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                HideRenderers(follower.gameObject);
            Cursor.visible = false;
            PauseManager.RequestPlayerInputPause(OpeningPause);
            _player.enabled = false;
            _physics.ResetAfterSpawn();
            _physics.enabled = false;
            _body.simulated = false;
            _irisView.Initialize(_player.transform, _camera);
            _monologueBackground = GetComponent<StartSceneMonologueBackgroundView>();
            if (_monologueBackground == null)
                _monologueBackground = gameObject.AddComponent<StartSceneMonologueBackgroundView>();
            _monologueBackground.Show(_dialogueCanvas);
        }

        private void Start()
        {
            if (_captured) _sequence = StartCoroutine(PlayOpening());
        }

        private IEnumerator PlayOpening()
        {
            Phase = StartScenePhase.Monologue;
            yield return PlayDialogue(_monologue);
            if (!_captured) yield break;

            _monologueBackground.Hide();
            Phase = StartScenePhase.Falling;
            PlacePlayer(_fallStartPoint.position);
            RestoreRenderers();
            _irisView.ShowRestricted();
            _physics.enabled = true;
            _body.simulated = true;
            GameArchitecture.Interface.SendEvent(new CameraSceneReadyEvent(gameObject.scene));
            // ResetAfterSpawn clears stale ground state. Only a real landing advances this part.
            while (!_playerModel.IsGrounded.Value || _physics.Velocity.y > 0f) yield return null;
            RecordLanding();
            Phase = StartScenePhase.FallDialogue;
            yield return PlayDialogue(_fallDialogue);
            if (!_captured) yield break;

            _player.enabled = _playerEnabled;
            PauseManager.ReleasePlayerInputPause(OpeningPause);
            Phase = StartScenePhase.WaitingForSwitch;
//------ 私の担当範囲 BEGIN ------
            while (!IsSwitchActivated())
//------ 私の担当範囲 END ------
            {
                yield return null;
            }

            Phase = StartScenePhase.ReleasingIris;
            PauseManager.RequestPlayerInputPause(OpeningPause);
            _player.enabled = false;
            _physics.StopHorizontal();
            yield return _irisView.Open();
            Phase = StartScenePhase.EncounterDialogue;
            yield return PlayDialogue(_encounterDialogue);
            if (!_captured) yield break;
            Phase = StartScenePhase.Completed;
            Restore();
            _sequence = null;
        }

//------ 私の担当範囲 BEGIN ------
        private bool IsSwitchActivated()
        {
            if (_triggerImmediatelyOnSwitchContact)
            {
                return Phase == StartScenePhase.WaitingForSwitch && _footSwitch.IsOn.Value;
            }

            bool isFullyPressed = IsFullyPressed();
            _pressedElapsed = isFullyPressed ? _pressedElapsed + Time.deltaTime : 0f;
            return isFullyPressed && _pressedElapsed >= _pressCompletionDelay;
        }

//------ 私の担当範囲 END ------
        private IEnumerator PlayDialogue(DialogueData data)
        {
            // DialogueModel.Finish clears its data after notifying IsPlaying subscribers.
            yield return null;
            while (_dialogueModel.IsPlaying.Value) yield return null;
            this.SendCommand(new StartDialogueCommand(data));
            if (!_dialogueModel.IsPlaying.Value || _dialogueModel.CurrentDialogue != data)
            {
                Debug.LogError("StartSceneController: 会話を開始できなかったため演出を中断します。", this);
                enabled = false;
                yield break;
            }
            while (_dialogueModel.IsPlaying.Value && _dialogueModel.CurrentDialogue == data) yield return null;
            yield return new WaitForSeconds(_dialogueExitDelay);
        }

        private bool IsFullyPressed()
        {
            if (Phase != StartScenePhase.WaitingForSwitch || !_footSwitch.IsOn.Value ||
                !_playerModel.IsGrounded.Value || !PauseManager.CanPlayerInput ||
                _playerModel.IsLoading.Value || _playerModel.IsRespawning.Value) return false;
            var playerCollider = _player.GetComponent<Collider2D>();
            var switchCollider = _footSwitch.GetComponent<Collider2D>();
            if (playerCollider == null || switchCollider == null) return false;
            Bounds playerBounds = playerCollider.bounds;
            Bounds switchBounds = switchCollider.bounds;
            return playerBounds.center.x >= switchBounds.min.x && playerBounds.center.x <= switchBounds.max.x &&
                   playerBounds.min.y <= switchBounds.center.y + 0.1f;
        }

        private void LateUpdate()
        {
            if (_captured) Cursor.visible = false;
        }

        private void Suspend(Behaviour component)
        {
            if (component == null || _suspended.Exists(state => state.component == component)) return;
            _suspended.Add((component, component.enabled));
            component.enabled = false;
        }

        private void HideRenderers(GameObject root)
        {
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (_renderers.Exists(state => state.renderer == renderer)) continue;
                _renderers.Add((renderer, renderer.forceRenderingOff));
                renderer.forceRenderingOff = true;
            }
        }

        private void RestoreRenderers()
        {
            foreach (var state in _renderers)
                if (state.renderer != null) state.renderer.forceRenderingOff = state.hidden;
            _renderers.Clear();
        }

        private void PlacePlayer(Vector3 position)
        {
            _player.transform.position = position;
            _body.position = position;
            _physics.ResetAfterSpawn();
            PlayerRespawnController.ResetFollowers(_player.transform);
            Physics2D.SyncTransforms();
        }

        private void RecordLanding()
        {
            this.SendCommand(new RecordPlayerSpawnCommand(new PlayerSpawnRecord(
                gameObject.scene.path, gameObject.scene.handle, _player.transform.position, _player.transform.rotation)));
        }

        private void Restore()
        {
            if (!_captured) return;
            _captured = false;
            if (_monologueBackground != null) _monologueBackground.Hide();
            if (_dialogueModel.IsPlaying.Value && (_dialogueModel.CurrentDialogue == _monologue ||
                _dialogueModel.CurrentDialogue == _fallDialogue || _dialogueModel.CurrentDialogue == _encounterDialogue))
                this.SendCommand(new EndDialogueCommand());
            _irisView.Restore();
            RestoreRenderers();
            if (!HasCompleted && _player != null && _body != null && _physics != null && _landingPoint != null)
            {
                PlacePlayer(_landingPoint.position);
                RecordLanding();
            }
            if (_body != null) _body.simulated = _simulation;
            if (_physics != null) _physics.enabled = _physicsEnabled;
            if (_player != null) _player.enabled = _playerEnabled;
            foreach (var state in _suspended)
                if (state.component != null) state.component.enabled = state.enabled;
            _suspended.Clear();
            if (_dialogueCanvas != null)
            {
                _dialogueCanvas.renderMode = _canvasMode;
                _dialogueCanvas.worldCamera = _canvasCamera;
                _dialogueCanvas.sortingOrder = _canvasOrder;
            }
            Cursor.SetCursor(_normalCursor.texture, _normalCursor.hotspot, _normalCursor.cursorMode);
            Cursor.visible = HasCompleted || _cursorWasVisible;
            PauseManager.ReleasePlayerInputPause(OpeningPause);
        }

        private void OnDisable()
        {
            if (_sequence != null) StopCoroutine(_sequence);
            _sequence = null;
            Restore();
            if (!HasCompleted) Phase = StartScenePhase.Cancelled;
        }
    }
}
