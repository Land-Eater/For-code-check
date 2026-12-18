// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: PlayerToUnityBridgeへの参照型変更のみ。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 429 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Ending/BossDefeatController.cs
// 帰属行: 3 / 432（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が4/432（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using player;
using QFramework;
using Qframeworks.Enemy.Boss;
using Qframeworks.Enemy.Burret;
using Qframeworks.Gimmick.Canon;
using Qframeworks.Gimmick.Laser;
using QFrameworks.Dialogue;
using QFrameworks.scene_transition;
using QFrameworks.SE;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace QFrameworks.Ending
{
    /// <summary>Owns only the final defeat. Normal boss death and revival remain unchanged.</summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(250)]
    public sealed class BossDefeatController : MonoBehaviour, IController
    {
        [Header("頂上のボタン・転移先")]
        [SerializeField] private FootSwitchRoot _footButton;
        [SerializeField] private BossController _boss;
        [SerializeField] private Transform _defeatPoint;
        [SerializeField] private BossStartController _intro;
        [SerializeField, Min(0f), Tooltip("Playerが着地してボタンの上を踏み込んだ状態を維持する時間。接触直後には操作を止めない。")]
        private float _pressCompletionDelay = 0.2f;

        [Header("最後の会話")]
        [SerializeField] private DialogueData _bossDialogue;
        [SerializeField] private DialogueData _playerDialogue;
        [SerializeField, Min(0f)] private float _dialogueExitDelay = 0.5f;

        [Header("演出")]
        [SerializeField, Min(0f)] private float _cameraMoveDuration = 0.8f;
        [SerializeField, Min(1f)] private float _minimumCameraSize = 7f;
        [SerializeField, Min(0f)] private float _deathDuration = 1.5f;
        [SerializeField, Min(0f)] private float _afterDeathDelay = 0.6f;
        [SerializeField, Min(0f)] private float _fadeDuration = 1f;
        [SerializeField, Tooltip("SERegisterに登録済みのID。空欄なら再生しない。")]
        private string _deathSoundId;
        [SerializeField] private string _endingScene = "EndingScene";
        [SerializeField] private Behaviour[] _suspendDuringSequence = Array.Empty<Behaviour>();

        private readonly List<(Behaviour component, bool enabled)> _behaviours = new();
        private readonly List<(Collider2D collider, bool enabled)> _colliders = new();
        private IUnRegister _switchRegistration;
        private Coroutine _sequence;
//------ 私の担当範囲 BEGIN ------
        private PlayerToUnityBridge _player;
//------ 私の担当範囲 END ------
        private PlayerPhysics _playerPhysics;
        private Rigidbody2D _playerBody;
        private Rigidbody2D _bossBody;
        private BossTeleportEffect _teleport;
        private DialogueController _dialogueUI;
        private DialogueModel _dialogueModel;
        private Camera _camera;
        private CanvasGroup _fade;
        private SpriteRenderer[] _bossRenderers;
        private Color[] _bossColors;
        private bool _playerSimulation;
        private bool _bossSimulation;
        private bool _bossActive;
        private bool _wasLoading;
        private bool _captured;
        private bool _leavingScene;
        private bool _requested;
        private bool _started;
        private float _pressedElapsed;
        private int _originalHP;
        private Vector3 _bossPosition;
        private Vector3 _cameraPosition;
        private float _cameraSize;
        private Rect _cameraRect;

        public bool IsPlaying { get; private set; }
        public bool HasCompleted { get; private set; }
        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void Start()
        {
            _started = true;
            Subscribe();
        }

        private void OnEnable()
        {
            if (_started) Subscribe();
        }

        private void Subscribe()
        {
            _switchRegistration?.UnRegister();
            if (_footButton == null)
            {
                Debug.LogError("BossDefeatController: 頂上のFootButtonを設定してください。", this);
                return;
            }
            _switchRegistration = _footButton.IsOn.RegisterWithInitValue(on =>
            {
                if (on && !IsPlaying && !HasCompleted) _requested = true;
                else if (!on && !IsPlaying)
                {
                    _requested = false;
                    _pressedElapsed = 0f;
                }
            });
        }

        private void Update()
        {
            if (!_requested || IsPlaying || HasCompleted) return;
            if (!IsButtonFullyPressed())
            {
                _pressedElapsed = 0f;
                return;
            }
            _pressedElapsed += Time.deltaTime;
            if (_pressedElapsed >= _pressCompletionDelay) TryBegin();
        }

        private bool IsButtonFullyPressed()
        {
            if (_footButton == null || !_footButton.IsOn.Value || !PauseManager.CanPlayerInput ||
                !this.GetModel<PlayerModel>().IsGrounded.Value) return false;
            if (_player == null || !_player.gameObject.activeInHierarchy)
            {
//------ 私の担当範囲 BEGIN ------
                foreach (var candidate in FindObjectsByType<PlayerToUnityBridge>(FindObjectsSortMode.None))
//------ 私の担当範囲 END ------
                    if (candidate.CompareTag("Player")) { _player = candidate; break; }
            }
            if (_player == null) return false;
            var playerCollider = _player.GetComponent<Collider2D>();
            var buttonCollider = _footButton.GetComponent<Collider2D>();
            if (playerCollider == null || buttonCollider == null) return false;
            Bounds playerBounds = playerCollider.bounds;
            Bounds buttonBounds = buttonCollider.bounds;
            // FootSensor can enter the trigger before landing; side grazes also turn IsOn on.
            return playerBounds.center.x >= buttonBounds.min.x && playerBounds.center.x <= buttonBounds.max.x &&
                   playerBounds.min.y <= buttonBounds.center.y + 0.1f;
        }

        public bool TryBegin()
        {
            if (!Application.isPlaying || !isActiveAndEnabled || IsPlaying || HasCompleted ||
                !PauseManager.CanPlayerInput || (_intro != null && _intro.IsPlaying)) return false;
            _dialogueModel = this.GetModel<DialogueModel>();
            PlayerModel playerModel = this.GetModel<PlayerModel>();
            if (_dialogueModel.IsPlaying.Value || playerModel.IsLoading.Value ||
                playerModel.IsRespawning.Value || playerModel.CurrentHP.Value <= 0) return false;

            _requested = false;
            _pressedElapsed = 0f;
            ResolveReferences();
            if (!ValidateConfiguration()) return false;
            CaptureAndSuspend();
            IsPlaying = true;
            _sequence = StartCoroutine(PlaySequence());
            return true;
        }

        private void ResolveReferences()
        {
            _player = null;
//------ 私の担当範囲 BEGIN ------
            foreach (var candidate in FindObjectsByType<PlayerToUnityBridge>(FindObjectsSortMode.None))
//------ 私の担当範囲 END ------
                if (candidate.CompareTag("Player")) { _player = candidate; break; }
            if (_player != null)
            {
                _playerPhysics = _player.GetComponent<PlayerPhysics>();
                _playerBody = _player.GetComponent<Rigidbody2D>();
                _camera = _player.GetComponentInChildren<Camera>();
            }
            if (_camera == null) _camera = Camera.main;
            if (_boss != null)
            {
                _bossBody = _boss.GetComponent<Rigidbody2D>();
                _teleport = _boss.GetComponent<BossTeleportEffect>();
            }
            _dialogueUI = FindFirstObjectByType<DialogueController>();
        }

        private bool ValidateConfiguration()
        {
            if (_boss == null || !_boss.gameObject.activeInHierarchy || _boss.Model == null ||
                _bossBody == null || _defeatPoint == null || _teleport == null ||
                _player == null || _playerBody == null || _playerPhysics == null || _camera == null ||
                _dialogueUI == null || !_dialogueUI.isActiveAndEnabled ||
                _bossDialogue == null || _bossDialogue.LineCount == 0 ||
                _playerDialogue == null || _playerDialogue.LineCount == 0)
            {
                Debug.LogError("BossDefeatController: Boss、転移先、Player、Camera、DialogueSystem、会話データの設定を確認してください。", this);
                return false;
            }
            if (string.IsNullOrWhiteSpace(_endingScene) || !Application.CanStreamedLevelBeLoaded(_endingScene))
            {
                Debug.LogError("BossDefeatController: EndingSceneをBuild ProfilesのScene Listに登録してください。", this);
                return false;
            }
            return true;
        }

        private void CaptureAndSuspend()
        {
            _captured = true;
            _originalHP = _boss.Model.CurrentHP.Value;
            _bossPosition = _boss.transform.position;
            _bossActive = _boss.gameObject.activeSelf;
            _playerSimulation = _playerBody.simulated;
            _cameraPosition = _camera.transform.position;
            _cameraSize = _camera.orthographicSize;
            _cameraRect = _camera.rect;
            _wasLoading = this.GetModel<PlayerModel>().IsLoading.Value;
            this.SendCommand(new ChangePlayerIsloadingCommand(true));

            Suspend(_boss); // Cancels its current teleport/laser/pulse and prevents revival.
            _bossSimulation = _bossBody.simulated; // CancelTeleport restores the pre-teleport value.
            foreach (var animator in _boss.GetComponentsInChildren<Animator>(true)) Suspend(animator);
            Suspend(_player);
            Suspend(_player.GetComponent<PlayerRespawnController>());
            Suspend(_player.GetComponent<PlayerDamageReceiver>());
            _playerPhysics.ResetAfterSpawn();
            Suspend(_playerPhysics);
            _playerBody.linearVelocity = Vector2.zero;
            _playerBody.simulated = false;
            _bossBody.linearVelocity = Vector2.zero;
            _bossBody.simulated = false;
            DisableColliders(_player.gameObject);
            DisableColliders(_boss.gameObject);
            Suspend(_camera.GetComponent<CameraController>());
            Suspend(_camera.GetComponent<CinemachineBrain>());
            Suspend(_camera.GetComponent<PixelPerfectCamera>());
            _camera.rect = new Rect(0, 0, 1, 1);
            SuspendAll<SettingsMenu>();
            SuspendAll<ClipBoardInput>();
            SuspendAll<InputController>();
            SuspendAll<BurretGenerator>();
            SuspendAll<CanonController>();
            SuspendAll<LaserCannonController>();
            foreach (Behaviour component in _suspendDuringSequence) Suspend(component);

            // Hide already-fired projectiles as well as stopping their emitters.
            foreach (var bullet in FindObjectsByType<BurretController>(FindObjectsSortMode.None))
                if (bullet.gameObject.scene == gameObject.scene) Destroy(bullet.gameObject);

            var canvas = EndingPresentation.CreateCanvas(transform, "DefeatFade", 30000);
            var image = EndingPresentation.CreateImage(canvas.transform, "Black", Color.black);
            _fade = image.gameObject.AddComponent<CanvasGroup>();
            _fade.alpha = 0;
            _fade.blocksRaycasts = false;
        }

        private IEnumerator PlaySequence()
        {
            yield return null;
            SetBossPosition(_defeatPoint.position);
            _teleport.Begin();
            Vector3 start = _camera.transform.position;
            Vector3 target = (_player.transform.position + _defeatPoint.position) * 0.5f;
            target.z = start.z;
            float separation = Mathf.Abs(_player.transform.position.x - _defeatPoint.position.x);
            float targetSize = Mathf.Max(_minimumCameraSize,
                Mathf.Abs(_player.transform.position.y - _defeatPoint.position.y) * 0.5f + 4f,
                (separation * 0.5f + 4f) / Mathf.Max(0.1f, _camera.aspect));
            float elapsed = 0f;
            while (elapsed < _cameraMoveDuration || _teleport.IsPlaying)
            {
                elapsed += Time.deltaTime;
                float t = _cameraMoveDuration <= 0 ? 1 : Mathf.Clamp01(elapsed / _cameraMoveDuration);
                _camera.transform.position = Vector3.Lerp(start, target, Mathf.SmoothStep(0, 1, t));
                _camera.orthographicSize = Mathf.Lerp(_cameraSize, targetSize, t);
                _teleport.Tick(Time.deltaTime);
                yield return null;
            }
            _camera.transform.position = target;
            _camera.orthographicSize = targetSize;
            yield return PlayDialogue(_bossDialogue);
            if (!IsPlaying) yield break;

            // ApplyDamage on the disabled controller rejects damage. Use the existing command.
            this.SendCommand(new DamageBossCommand(_boss.Model, _boss.Model.CurrentHP.Value));
            Suspend(_boss.GetComponent<BossView>());
            _bossRenderers = _boss.GetComponentsInChildren<SpriteRenderer>(true);
            _bossColors = new Color[_bossRenderers.Length];
            for (int i = 0; i < _bossRenderers.Length; i++) _bossColors[i] = _bossRenderers[i].color;
            if (!string.IsNullOrWhiteSpace(_deathSoundId)) this.SendCommand(new PlaySoundCommand(_deathSoundId));
            elapsed = 0;
            while (elapsed < _deathDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = 1f - Mathf.Clamp01(elapsed / _deathDuration);
                for (int i = 0; i < _bossRenderers.Length; i++)
                {
                    if (_bossRenderers[i] == null) continue;
                    Color color = Color.Lerp(_bossColors[i], Color.white, 1f - alpha);
                    color.a = _bossColors[i].a * alpha;
                    _bossRenderers[i].color = color;
                }
                yield return null;
            }
            _boss.gameObject.SetActive(false);
            yield return new WaitForSeconds(_afterDeathDelay);
            yield return PlayDialogue(_playerDialogue);
            if (!IsPlaying) yield break;

            _fade.blocksRaycasts = true;
            yield return EndingPresentation.Fade(_fade, 1, _fadeDuration);
            var operation = this.SendCommand(new LoadSceneCommand(_endingScene));
            if (operation == null)
            {
                CancelSequence();
                yield break;
            }
            // Persistent actors stay stopped until EndingController hides/disposes GameSetup.
            _leavingScene = true;
            HasCompleted = true;
            yield return operation;
        }

        private IEnumerator PlayDialogue(DialogueData data)
        {
            // Resume on a later frame, never inside DialogueModel.Finish's notification.
            yield return null;
            this.SendCommand(new StartDialogueCommand(data));
            if (!_dialogueModel.IsPlaying.Value || _dialogueModel.CurrentDialogue != data)
            {
                Debug.LogError("BossDefeatController: 会話を開始できなかったため、演出を中断します。", this);
                CancelSequence();
                yield break;
            }
            while (_dialogueModel.IsPlaying.Value && _dialogueModel.CurrentDialogue == data)
                yield return null;
            yield return new WaitForSeconds(_dialogueExitDelay);
        }

        private void SuspendAll<T>() where T : Behaviour
        {
            foreach (var component in FindObjectsByType<T>(FindObjectsSortMode.None)) Suspend(component);
        }

        private void Suspend(Behaviour component)
        {
            if (component == null || component == this || component == _dialogueUI ||
                _behaviours.Exists(item => item.component == component)) return;
            _behaviours.Add((component, component.enabled));
            component.enabled = false;
        }

        private void DisableColliders(GameObject root)
        {
            foreach (var collider in root.GetComponentsInChildren<Collider2D>(true))
            {
                _colliders.Add((collider, collider.enabled));
                collider.enabled = false;
            }
        }

        private void SetBossPosition(Vector3 position)
        {
            _bossBody.position = position;
            _boss.transform.position = position;
        }

        private void CancelSequence()
        {
            IsPlaying = false;
            _requested = false;
            _pressedElapsed = 0f;
            if (_sequence != null) StopCoroutine(_sequence);
            _sequence = null;
            if (!_captured) return;
            _captured = false;
            if (_dialogueModel.IsPlaying.Value &&
                (_dialogueModel.CurrentDialogue == _bossDialogue || _dialogueModel.CurrentDialogue == _playerDialogue))
                this.SendCommand(new EndDialogueCommand());
            if (_teleport != null) _teleport.Cancel();
            if (_boss != null && !_leavingScene)
            {
                if (_originalHP > 0 && _boss.Model.IsDead)
                {
                    this.SendCommand(new ReviveBossCommand(_boss.Model));
                    this.SendCommand(new DamageBossCommand(_boss.Model, _boss.Model.CurrentHP.Value - _originalHP));
                }
                if (_bossBody != null)
                {
                    SetBossPosition(_bossPosition);
                    _bossBody.simulated = _bossSimulation;
                }
                _boss.gameObject.SetActive(_bossActive);
            }
            if (_bossRenderers != null)
                for (int i = 0; i < _bossRenderers.Length; i++)
                    if (_bossRenderers[i] != null) _bossRenderers[i].color = _bossColors[i];
            if (_playerPhysics != null) _playerPhysics.ResetAfterSpawn();
            if (_playerBody != null) _playerBody.simulated = _playerSimulation;
            if (_camera != null)
            {
                _camera.transform.position = _cameraPosition;
                _camera.orthographicSize = _cameraSize;
                _camera.rect = _cameraRect;
            }
            foreach (var state in _colliders)
                if (state.collider != null) state.collider.enabled = state.enabled;
            for (int i = _behaviours.Count - 1; i >= 0; i--)
                if (_behaviours[i].component != null && (!_leavingScene ||
                    (_behaviours[i].component.gameObject.scene != gameObject.scene &&
                     !(_behaviours[i].component is CameraController))))
                    _behaviours[i].component.enabled = _behaviours[i].enabled;
            // CameraController.OnEnable initializes the active scene. During Single unload
            // there is no loaded scene; the old gameplay camera stays off until ED disposes it.
            _colliders.Clear();
            _behaviours.Clear();
            this.SendCommand(new ChangePlayerIsloadingCommand(_wasLoading));
            if (_fade != null) Destroy(_fade.transform.parent.gameObject);
        }

        private void OnDisable()
        {
            _switchRegistration?.UnRegister();
            _switchRegistration = null;
            CancelSequence();
        }

        private void OnDrawGizmosSelected()
        {
            if (_defeatPoint == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(_defeatPoint.position, 1f);
            if (_footButton != null) Gizmos.DrawLine(_footButton.transform.position, _defeatPoint.position);
        }
    }
}
