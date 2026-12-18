// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: PlayerToUnityBridgeへの参照型変更のみ。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 925 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Enemy/Boss/BossStartController.cs
// 帰属行: 3 / 928（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が4/928（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using player;
using QFramework;
using QFrameworks.Dialogue;
using QFrameworks.SE;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Qframeworks.Enemy.Boss
{
    /// <summary>ボス戦導入だけを制御する。通常の会話・Player・Cameraの実装は変更しない。</summary>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class BossStartController : MonoBehaviour, IController
    {
        [Header("会話（行番号は0から開始）")]
        [SerializeField] private DialogueData _dialogue;
        [SerializeField, Min(1), Tooltip("この行の前にBossをPointAへ登場させる。")]
        private int _bossAppearanceLine = 1;
        [SerializeField, Min(2), Tooltip("この行の前に扉を閉じ、PlayerをPointBへ飛ばす。")]
        private int _blowAwayLine = 2;
        [SerializeField, Min(3), Tooltip("この行の前にPlayerを落下させ、BossをPointCへ移す。")]
        private int _bossAtBottomLine = 3;
        [SerializeField, Min(4), Tooltip("着地後のBossの台詞に続く、Playerの最終会話の開始行。")]
        private int _finalPlayerLine = 4;

        [Header("登場・落下位置")]
        [SerializeField] private BossController _boss;
        [SerializeField] private Transform _pointA;
        [SerializeField] private Transform _pointB;
        [SerializeField] private Transform _pointC;
        [SerializeField, Tooltip("最下部の床Collider。同じTilemapを使う場合はBottom Contact Pointも指定する。")]
        private Collider2D _bottomCollider;
        [SerializeField, Tooltip("最下部の床上面。Playerの足元の高さをこの位置と比較する。")]
        private Transform _bottomContactPoint;
        [SerializeField, Min(0.01f)] private float _landingHeightTolerance = 0.75f;
        [SerializeField, Min(1f), Tooltip("着地できない設定の場合、導入を中断して開始位置へ戻すまでの秒数。")]
        private float _fallTimeout = 20f;

        [Header("扉・SE")]
        [SerializeField] private Transform _door;
        [SerializeField] private Transform _doorClosedPoint;
        [SerializeField, Min(0f)] private float _doorCloseDuration = 0.5f;
        [SerializeField, Tooltip("SERegisterに登録済みのID。空欄なら再生しない。")]
        private string _bossSoundId;
        [SerializeField, Min(0f)] private float _blowAwayDuration = 0.8f;
        [SerializeField, Tooltip("導入開始前から停止する自動射撃など。終了・中断時に元の有効状態へ戻す。")]
        private Behaviour[] _suspendDuringIntro = Array.Empty<Behaviour>();

        [Header("Player・Camera（未指定なら実行中のPlayerから取得）")]
//------ 私の担当範囲 BEGIN ------
        [SerializeField] private PlayerToUnityBridge _player;
//------ 私の担当範囲 END ------
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private CameraBoundary _cameraBoundary;
        [SerializeField, Min(0f)] private float _cameraMoveDuration = 0.8f;
        [SerializeField, Min(1), Tooltip("落下完了時のAssets Pixels Per Unit。小さい値ほど画面に映る範囲が広がる。")]
        private int _battleAssetsPixelsPerUnit = 32;
        [SerializeField, Tooltip("扉が閉じた後も戦闘へ戻れるよう、戦闘開始時の着地点をリスポーン位置として記録する。")]
        private bool _recordBattleSpawn = true;

        [Header("会話UI（未指定なら通常のDialogueSystemから取得）")]
        [SerializeField] private DialogueController _dialogueController;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private TMP_Text _dialogueText;
        [SerializeField] private Image _characterImage;
        [SerializeField, Tooltip("通常DialogueControllerが起動時にUIを隠すため、表示位置は明示する。")]
        private Vector2 _panelVisiblePosition;
        [SerializeField] private Vector2 _panelHiddenOffset = new Vector2(0f, -600f);
        [SerializeField] private RectTransform _leftBar;
        [SerializeField] private Vector2 _leftBarVisiblePosition;
        [SerializeField] private RectTransform _rightBar;
        [SerializeField] private Vector2 _rightBarVisiblePosition;
        [SerializeField] private RectTransform[] _hudRoots = Array.Empty<RectTransform>();
        [SerializeField] private Vector2 _hudOffset = new Vector2(0f, 400f);
        [SerializeField, Min(0f)] private float _uiPreludeDuration = 1f;
        [SerializeField, Min(0f)] private float _panelDuration = 1.5f;
        [SerializeField, Min(0f)] private float _uiExitDuration = 0.35f;
        [SerializeField, Min(0f)] private float _typewriterInterval = 0.05f;

        private readonly List<SavedBehaviour> _savedBehaviours = new List<SavedBehaviour>();
        private readonly List<SavedBehaviour> _waitingBehaviours = new List<SavedBehaviour>();
        private readonly List<SavedUI> _savedUI = new List<SavedUI>();
        private PlayerPhysics _playerPhysics;
        private Rigidbody2D _playerBody;
        private Rigidbody2D _bossBody;
        private PixelPerfectCamera _pixelPerfectCamera;
        private BossTeleportEffect _teleportEffect;
        private DialogueModel _dialogueModel;
        private PlayerModel _playerModel;
        private Coroutine _sequence;
        private bool _ownsActors;
        private bool _waitingPrepared;
        private bool _isWaitingForClick;
        private bool _playerSimulation;
        private bool _playerPhysicsEnabled;
        private bool _bossSimulation;
        private bool _bossEnabled;
        private bool _bossActive;
        private bool _isQuitting;
        private bool _isTyping;
        private float _typingElapsed;
        private int _textCharacterCount;
        private int _originalAssetsPPU;
        private bool _originalPixelPerfectEnabled;
        private float _originalCameraSize;
        private Rect _originalCameraRect;
        private bool _isFallZooming;
        private float _fallStartHeight;
        private float _fallEndHeight;
        private float _fallStartCameraSize;
        private float _fallZoomProgress;
        private int _clickAllowedAfterFrame;
        private Sprite _defaultPortrait;
        private Vector3 _originalPlayerPosition;
        private Vector3 _originalBossPosition;
        private Vector3 _originalDoorPosition;
        private Vector3 _originalCameraPosition;
        private Vector3 _cameraPosition;
        private Transform _cameraTarget;
        private Vector3 _cameraBlendStart;
        private float _cameraBlendElapsed;
        private bool _isCameraBlending;
        private bool _hasStarted;
        private bool _reportedInvalidConfiguration;
        private Renderer[] _appearanceRenderers;
        private bool[] _appearanceVisibility;

        public bool IsPlaying { get; private set; }
        public bool HasCompleted { get; private set; }
        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private readonly struct SavedBehaviour
        {
            public readonly Behaviour Component;
            public readonly bool Enabled;
            public SavedBehaviour(Behaviour component)
            {
                Component = component;
                Enabled = component.enabled;
            }
        }

        private readonly struct SavedUI
        {
            public readonly RectTransform Root;
            public readonly Vector2 Position;
            public readonly bool Active;
            public SavedUI(RectTransform root)
            {
                Root = root;
                Position = root.anchoredPosition;
                Active = root.gameObject.activeSelf;
            }
        }

        private void Start()
        {
            _hasStarted = true;
            PrepareWaitingBoss();
        }

        private void OnEnable()
        {
            if (_hasStarted && !HasCompleted) PrepareWaitingBoss();
        }

        private void OnTriggerEnter2D(Collider2D other) => TryBeginFromContact(other);
        private void OnTriggerStay2D(Collider2D other) => TryBeginFromContact(other);

        private void TryBeginFromContact(Collider2D other)
        {
            if (IsPlaying || HasCompleted || other == null) return;
//------ 私の担当範囲 BEGIN ------
            PlayerToUnityBridge candidate = other.GetComponentInParent<PlayerToUnityBridge>();
//------ 私の担当範囲 END ------
            if (candidate == null ||
                (!other.CompareTag("Player") && !candidate.CompareTag("Player"))) return;
            _player = candidate;
            TryBegin();
        }

        // 左クリック以外の入力を割り当てる場合も、同じ進行経路を利用できる。
        public bool TryBegin()
        {
            if (!isActiveAndEnabled || IsPlaying || HasCompleted || !PauseManager.CanPlayerInput)
                return false;
            _dialogueModel = this.GetModel<DialogueModel>();
            _playerModel = this.GetModel<PlayerModel>();
            if (_dialogueModel.IsPlaying.Value || _playerModel.IsLoading.Value ||
                _playerModel.IsRespawning.Value || _playerModel.CurrentHP.Value <= 0) return false;
            ResolveReferences();
            if (!ValidateReferences()) return false;
            PrepareWaitingBoss();
            CaptureActors();

            // DialogueController.OnDisableは再生中の会話を終えるため、Beginの前に停止する。
            foreach (DialogueController controller in
                     FindObjectsByType<DialogueController>(FindObjectsSortMode.None))
            {
                Suspend(controller);
            }
            CaptureUI();
            SaveBehaviour(_player);
            Suspend(_player.GetComponent<PlayerRespawnController>());
            Suspend(_player.GetComponent<PlayerDamageReceiver>());
            // 通常Cameraを停止してからBrainを保存する。復帰時もBrainを先に戻す。
            CinemachineBrain brain = _mainCamera.GetComponent<CinemachineBrain>();
            Suspend(_mainCamera.GetComponent<CameraController>());
            SaveBehaviour(brain);
            if (brain != null) brain.enabled = false;
            HoldPlayer();
            IsPlaying = true;
            _clickAllowedAfterFrame = Time.frameCount;
            this.SendCommand(new StartDialogueCommand(_dialogue));
            if (!OwnsDialogue())
            {
                CancelIntro();
                return false;
            }
            _sequence = StartCoroutine(OpenDialogue());
            return true;
        }

        public bool AdvanceDialogue()
        {
            if (!IsPlaying || !_isWaitingForClick || !CanProgress() || !OwnsDialogue()) return false;
            if (_isTyping)
            {
                _isTyping = false;
                _dialogueText.maxVisibleCharacters = int.MaxValue;
                return true;
            }
            _isWaitingForClick = false;
            int nextLine = _dialogueModel.CurrentLineIndex.Value + 1;
            _sequence = StartCoroutine(Progress(nextLine));
            return true;
        }

        private void Update()
        {
            if (!IsPlaying) return;
            if (!OwnsDialogue() || _player == null || _boss == null || _mainCamera == null ||
                _panel == null || _dialogueText == null || _pointA == null || _pointB == null ||
                _pointC == null || _bottomCollider == null || _playerModel.IsLoading.Value ||
                _playerModel.IsRespawning.Value || _playerModel.CurrentHP.Value <= 0)
            {
                CancelIntro();
                return;
            }
            if (!CanProgress()) return;
            if (_dialogueModel.IsSkipRequested)
            {
                // Run remaining gameplay directions without displaying or waiting for dialogue.
                _isTyping = false;
                _dialogueText.text = string.Empty;
                _panel.gameObject.SetActive(false);
                AdvanceDialogue();
                return;
            }
            if (_isTyping)
            {
                _typingElapsed += Time.deltaTime;
                int visible = Mathf.Min(_textCharacterCount,
                    Mathf.FloorToInt(_typingElapsed / _typewriterInterval));
                _dialogueText.maxVisibleCharacters = visible;
                _isTyping = visible < _textCharacterCount;
            }
            Mouse mouse = Mouse.current;
            if (Application.isFocused && Time.frameCount > _clickAllowedAfterFrame &&
                mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                AdvanceDialogue();
            }
        }

        private void LateUpdate()
        {
            if (!IsPlaying || _mainCamera == null) return;
            if (_isFallZooming && CanProgress()) UpdateFallZoom();
            if (CanProgress() && _cameraTarget != null)
            {
                _cameraBlendElapsed += Time.deltaTime;
                float progress = _cameraMoveDuration <= 0f ? 1f :
                    Mathf.Clamp01(_cameraBlendElapsed / _cameraMoveDuration);
                Vector3 target = _cameraTarget.position;
                target.z = _originalCameraPosition.z;
                Vector3 desired = _isCameraBlending
                    ? Vector3.Lerp(_cameraBlendStart, target, EaseOut(progress)) : target;
                if (_cameraBoundary == null ||
                    _cameraBoundary.TryConstrainMovement(_cameraPosition, desired, _mainCamera,
                        out desired)) _cameraPosition = desired;
                if (progress >= 1f) _isCameraBlending = false;
            }
            // Playerの子であっても、親の移動でカメラが流されないようworld座標を保持する。
            _mainCamera.transform.position = _cameraPosition;
        }

        private IEnumerator OpenDialogue()
        {
            // 入力Pauseを通常Controllerに一度処理させ、保持中の移動方向も解除する。
            yield return null;
            if (_player != null) _player.enabled = false;
            SetCameraTarget(_player.transform);
            yield return AnimateUI(true, false, _uiPreludeDuration);
            yield return AnimatePanel(true, _panelDuration);
            PresentCurrentLine();
        }

        private IEnumerator Progress(int nextLine)
        {
            if (nextLine >= _dialogue.LineCount)
            {
                yield return FinishIntro();
                yield break;
            }
            if (nextLine == _bossAppearanceLine)
            {
                yield return AppearBoss(_pointA);
            }
            else if (nextLine == _blowAwayLine)
            {
                SetCameraTarget(_player.transform);
                yield return CloseDoorAndBlowAway();
            }
            else if (nextLine == _bossAtBottomLine)
            {
                yield return FallToBottom();
                if (!IsPlaying) yield break;
                yield return AppearBoss(_pointC);
            }
            else if (nextLine == _finalPlayerLine)
            {
                yield return FocusCamera(_player.transform);
            }
            if (!OwnsDialogue()) yield break;
            this.SendCommand(new NextDialogueCommand());
            PresentCurrentLine();
        }

        private IEnumerator AppearBoss(Transform point)
        {
            _appearanceRenderers = _boss.GetComponentsInChildren<Renderer>(true);
            _appearanceVisibility = new bool[_appearanceRenderers.Length];
            for (int i = 0; i < _appearanceRenderers.Length; i++)
            {
                _appearanceVisibility[i] = _appearanceRenderers[i].enabled;
                _appearanceRenderers[i].enabled = false;
            }
            SetPosition(_boss.transform, _bossBody, point.position);
            _boss.gameObject.SetActive(true);
            // 初登場ではBossInitializer.Startを完了させてから転移エフェクトを開始する。
            yield return null;
            while (!CanProgress()) yield return null;
            RestoreAppearanceVisibility();
            _bossBody.simulated = false;
            SetCameraTarget(_boss.transform);
            if (_teleportEffect != null) _teleportEffect.Begin();
            float elapsed = 0f;
            while (elapsed < _cameraMoveDuration ||
                   (_teleportEffect != null && _teleportEffect.IsPlaying))
            {
                if (CanProgress())
                {
                    elapsed += Time.deltaTime;
                    if (_teleportEffect != null) _teleportEffect.Tick(Time.deltaTime);
                }
                yield return null;
            }
        }

        private IEnumerator CloseDoorAndBlowAway()
        {
            if (!string.IsNullOrWhiteSpace(_bossSoundId))
                this.SendCommand(new PlaySoundCommand(_bossSoundId));
            Vector3 start = _player.transform.position;
            Vector3 doorStart = _door != null ? _door.position : Vector3.zero;
            float elapsed = 0f;
            float duration = Mathf.Max(_blowAwayDuration, _doorCloseDuration);
            do
            {
                if (CanProgress())
                {
                    elapsed += Time.deltaTime;
                    float travel = _blowAwayDuration <= 0f ? 1f :
                        Mathf.Clamp01(elapsed / _blowAwayDuration);
                    SetPosition(_player.transform, _playerBody,
                        Vector3.Lerp(start, _pointB.position, EaseOut(travel)));
                    if (_door != null && _doorClosedPoint != null)
                    {
                        float close = _doorCloseDuration <= 0f ? 1f :
                            Mathf.Clamp01(elapsed / _doorCloseDuration);
                        Vector3 destination = _doorClosedPoint.position;
                        destination.z = doorStart.z;
                        _door.position = Vector3.Lerp(doorStart, destination, close);
                    }
                }
                yield return null;
            } while (elapsed < duration || !CanProgress());
            HoldPlayer();
        }

        private IEnumerator FallToBottom()
        {
            SetCameraTarget(_player.transform);
            _playerPhysics.ResetAfterSpawn();
            _playerBody.simulated = _playerSimulation;
            _playerPhysics.enabled = _playerPhysicsEnabled;
            Physics2D.SyncTransforms();
            BeginFallZoom();
            float elapsed = 0f;
            do
            {
                yield return null;
                if (!CanProgress()) continue;
                elapsed += Time.deltaTime;
                if (HasLanded())
                {
                    CompleteFallZoom();
                    HoldPlayer();
                    yield break;
                }
            } while (elapsed < _fallTimeout);
            Debug.LogError("BossStartController: 最下部に着地できなかった。床・落下経路・Bottom Contact Pointを確認する。", this);
            CancelIntro();
        }

        private bool HasLanded()
        {
            if (!_playerBody.IsTouching(_bottomCollider) || _playerBody.linearVelocity.y > 0.1f)
                return false;
            if (_bottomCollider.isTrigger && !_playerModel.IsGrounded.Value) return false;
            if (_bottomContactPoint == null) return true;
            return Mathf.Abs(GetPlayerBottomHeight() - _bottomContactPoint.position.y) <= _landingHeightTolerance;
        }

        private float GetPlayerBottomHeight()
        {
            float bottom = float.PositiveInfinity;
            foreach (Collider2D collider in _player.GetComponentsInChildren<Collider2D>())
            {
                if (collider.enabled && !collider.isTrigger &&
                    collider.attachedRigidbody == _playerBody)
                {
                    bottom = Mathf.Min(bottom, collider.bounds.min.y);
                }
            }
            return float.IsPositiveInfinity(bottom) ? _player.transform.position.y : bottom;
        }

        private void BeginFallZoom()
        {
            _fallStartHeight = GetPlayerBottomHeight();
            float floorHeight = _bottomContactPoint != null
                ? _bottomContactPoint.position.y : _bottomCollider.bounds.max.y;
            // 着地判定が成立する高さまでに補間を終え、着地フレームの画角変更を防ぐ。
            _fallEndHeight = floorHeight + _landingHeightTolerance;
            _fallStartCameraSize = _mainCamera.orthographicSize;
            _fallZoomProgress = 0f;
            Rect rect = _mainCamera.rect;
            // PPUは整数なので、落下中はfloatのSizeを直接補間する。
            _pixelPerfectCamera.enabled = false;
            _mainCamera.rect = rect;
            _isFallZooming = true;
        }

        private void UpdateFallZoom()
        {
            float distance = _fallStartHeight - _fallEndHeight;
            float progress = distance > 0.0001f
                ? Mathf.Clamp01((_fallStartHeight - GetPlayerBottomHeight()) / distance) : 0f;
            // 跳ね返りや足元の一時的な上下動で、画角が戻らないようにする。
            _fallZoomProgress = Mathf.Max(_fallZoomProgress, progress);
            _mainCamera.orthographicSize = Mathf.Lerp(
                _fallStartCameraSize, GetBattleCameraSize(), _fallZoomProgress);
        }

        private float GetBattleCameraSize()
        {
            // 導入されているURP PixelPerfectCameraと同じ解像度・整数拡大率で計算する。
            // PixelPerfectCameraを停止中でも、解像度やTarget Textureの変更に対応する。
            RenderTexture texture = _mainCamera.targetTexture;
            int width = Mathf.Max(1, texture != null ? texture.width : Screen.width);
            int height = Mathf.Max(1, texture != null ? texture.height : Screen.height);
            int zoom = Mathf.Max(1, Mathf.Min(width / _pixelPerfectCamera.refResolutionX,
                height / _pixelPerfectCamera.refResolutionY));
            PixelPerfectCamera.CropFrame crop = _pixelPerfectCamera.cropFrame;
            float pixelHeight;
            if (crop == PixelPerfectCamera.CropFrame.Letterbox ||
                crop == PixelPerfectCamera.CropFrame.Windowbox ||
                crop == PixelPerfectCamera.CropFrame.StretchFill)
            {
                pixelHeight = _pixelPerfectCamera.refResolutionY;
            }
            else if (_pixelPerfectCamera.gridSnapping == PixelPerfectCamera.GridSnapping.UpscaleRenderTexture &&
                     (zoom > 1 || crop == PixelPerfectCamera.CropFrame.Pillarbox))
            {
                pixelHeight = height / zoom / 2 * 2;
            }
            else
            {
                pixelHeight = height / (float)zoom;
            }
            return Mathf.Max(0.0001f, pixelHeight * 0.5f / Mathf.Max(1, _battleAssetsPixelsPerUnit));
        }

        private void CompleteFallZoom()
        {
            _isFallZooming = false;
            _fallZoomProgress = 1f;
            _pixelPerfectCamera.assetsPPU = Mathf.Max(1, _battleAssetsPixelsPerUnit);
            _mainCamera.orthographicSize = GetBattleCameraSize();
            _pixelPerfectCamera.enabled = _originalPixelPerfectEnabled;
        }

        private IEnumerator FocusCamera(Transform target)
        {
            SetCameraTarget(target);
            float elapsed = 0f;
            while (elapsed < _cameraMoveDuration)
            {
                if (CanProgress()) elapsed += Time.deltaTime;
                yield return null;
            }
        }

        private void SetCameraTarget(Transform target)
        {
            _cameraTarget = target;
            _cameraBlendStart = _cameraPosition;
            _cameraBlendElapsed = 0f;
            _isCameraBlending = true;
        }

        private IEnumerator FinishIntro()
        {
            // 落下中に確定した画角を維持したまま、Player中心へ戻す。
            yield return null;
            while (!CanProgress()) yield return null;
            yield return FocusCamera(_player.transform);
            yield return AnimateUI(false, true, _uiExitDuration);
            if (_recordBattleSpawn)
            {
                UnityEngine.SceneManagement.Scene scene = gameObject.scene;
                this.SendCommand(new RecordPlayerSpawnCommand(new PlayerSpawnRecord(
                    scene.path, scene.handle, _player.transform.position, _player.transform.rotation)));
            }
            HasCompleted = true;
            IsPlaying = false;
            _sequence = null;
            this.SendCommand(new EndDialogueCommand());
            RestoreActors(true);
        }

        private void PresentCurrentLine()
        {
            DialogueLine line = _dialogueModel.GetCurrentLine();
            if (line == null)
            {
                CancelIntro();
                return;
            }
            _dialogueText.text = _dialogueModel.IsSkipRequested ? string.Empty : line.Text ?? string.Empty;
            if (_dialogueModel.IsSkipRequested) _panel.gameObject.SetActive(false);
            _dialogueText.maxVisibleCharacters = int.MaxValue;
            if (_characterImage != null)
            {
                _characterImage.sprite = line.CharacterImage != null ? line.CharacterImage : _defaultPortrait;
                _characterImage.enabled = _characterImage.sprite != null;
            }
            _dialogueText.ForceMeshUpdate();
            _textCharacterCount = _dialogueText.textInfo.characterCount;
            _typingElapsed = 0f;
            _isTyping = line.DisplayMode == DialogueDisplayMode.Typewriter &&
                _typewriterInterval > 0f && _textCharacterCount > 0;
            if (_isTyping) _dialogueText.maxVisibleCharacters = 0;
            _isWaitingForClick = true;
            _clickAllowedAfterFrame = Time.frameCount;
            _sequence = null;
        }

        private IEnumerator AnimateUI(bool show, bool includePanel, float duration)
        {
            Canvas.ForceUpdateCanvases();
            if (show)
            {
                if (_leftBar != null) _leftBar.gameObject.SetActive(true);
                if (_rightBar != null) _rightBar.gameObject.SetActive(true);
            }
            Vector2 leftHidden = _leftBarVisiblePosition +
                Vector2.left * (_leftBar != null ? _leftBar.rect.width : 0f);
            Vector2 rightHidden = _rightBarVisiblePosition +
                Vector2.right * (_rightBar != null ? _rightBar.rect.width : 0f);
            float elapsed = 0f;
            do
            {
                if (CanProgress())
                {
                    elapsed += Time.deltaTime;
                    float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                    if (_leftBar != null) _leftBar.anchoredPosition =
                        Vector2.Lerp(show ? leftHidden : _leftBarVisiblePosition,
                            show ? _leftBarVisiblePosition : leftHidden, t);
                    if (_rightBar != null) _rightBar.anchoredPosition =
                        Vector2.Lerp(show ? rightHidden : _rightBarVisiblePosition,
                            show ? _rightBarVisiblePosition : rightHidden, t);
                    foreach (SavedUI pose in _savedUI)
                    {
                        if (pose.Root == null || pose.Root == _panel ||
                            pose.Root == _leftBar || pose.Root == _rightBar) continue;
                        pose.Root.anchoredPosition = Vector2.Lerp(
                            show ? pose.Position : pose.Position + _hudOffset,
                            show ? pose.Position + _hudOffset : pose.Position, EaseOut(t));
                    }
                    if (includePanel && _panel != null)
                        _panel.anchoredPosition = Vector2.Lerp(_panelVisiblePosition,
                            _panelVisiblePosition + _panelHiddenOffset, EaseOut(t));
                }
                yield return null;
            } while (elapsed < duration || !CanProgress());
            if (!show)
            {
                if (_leftBar != null) _leftBar.gameObject.SetActive(false);
                if (_rightBar != null) _rightBar.gameObject.SetActive(false);
                if (includePanel) _panel.gameObject.SetActive(false);
            }
        }

        private IEnumerator AnimatePanel(bool show, float duration)
        {
            _panel.gameObject.SetActive(true);
            Vector2 from = _panelVisiblePosition + _panelHiddenOffset;
            Vector2 to = _panelVisiblePosition;
            float elapsed = 0f;
            do
            {
                if (CanProgress())
                {
                    elapsed += Time.deltaTime;
                    float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                    _panel.anchoredPosition = Vector2.Lerp(show ? from : to, show ? to : from, EaseOut(t));
                }
                yield return null;
            } while (elapsed < duration || !CanProgress());
        }

        private void PrepareWaitingBoss()
        {
            if (_waitingPrepared || HasCompleted || _boss == null || _dialogue == null ||
                _pointA == null || _pointB == null || _pointC == null) return;
            _bossEnabled = _boss.enabled;
            _bossActive = _boss.gameObject.activeSelf;
            _bossBody = _boss.GetComponent<Rigidbody2D>();
            _bossSimulation = _bossBody != null && _bossBody.simulated;
            _originalBossPosition = _boss.transform.position;
            _teleportEffect = _boss.GetComponent<BossTeleportEffect>();
            _boss.enabled = false;
            if (_bossBody != null) _bossBody.simulated = false;
            _boss.gameObject.SetActive(false);
            if (_suspendDuringIntro != null)
            {
                foreach (Behaviour component in _suspendDuringIntro)
                {
                    if (component == null || component == this || component == _boss) continue;
                    _waitingBehaviours.Add(new SavedBehaviour(component));
                    component.enabled = false;
                }
            }
            _waitingPrepared = true;
        }

        private void ResolveReferences()
        {
            if (_player == null || !_player.gameObject.activeInHierarchy)
            {
                _player = null;
//------ 私の担当範囲 BEGIN ------
                foreach (PlayerToUnityBridge candidate in FindObjectsByType<PlayerToUnityBridge>(FindObjectsSortMode.None))
//------ 私の担当範囲 END ------
                {
                    if (candidate.CompareTag("Player")) { _player = candidate; break; }
                }
            }
            if (_player != null)
            {
                _playerPhysics = _player.GetComponent<PlayerPhysics>();
                _playerBody = _player.GetComponent<Rigidbody2D>();
                if (_mainCamera == null || !_mainCamera.gameObject.activeInHierarchy)
                    _mainCamera = _player.GetComponentInChildren<Camera>();
            }
            if (_mainCamera != null) _pixelPerfectCamera = _mainCamera.GetComponent<PixelPerfectCamera>();
            if (_cameraBoundary == null)
            {
                foreach (CameraBoundary boundary in FindObjectsByType<CameraBoundary>(FindObjectsSortMode.None))
                {
                    if (boundary.gameObject.scene == gameObject.scene) { _cameraBoundary = boundary; break; }
                }
            }
            if (_dialogueController == null || !_dialogueController.gameObject.activeInHierarchy)
                _dialogueController = FindFirstObjectByType<DialogueController>();
            if (_dialogueController == null) return;
            Transform root = _dialogueController.transform.parent;
            if (root == null) root = _dialogueController.transform;
            if (_panel == null) _panel = FindNamed<RectTransform>(root, "TextBoxContent");
            if (_dialogueText == null && _panel != null)
                _dialogueText = _panel.GetComponentInChildren<TMP_Text>(true);
            if (_characterImage == null) _characterImage = FindNamed<Image>(root, "CharacterImage");
            if (_leftBar == null)
            {
                _leftBar = FindNamed<RectTransform>(root, "LeftBlackBar");
                if (_leftBar == null) _leftBar = FindNamed<RectTransform>(root, "LightBlackBar");
            }
            if (_rightBar == null) _rightBar = FindNamed<RectTransform>(root, "RightBlackBar");
            if (_hudRoots == null || _hudRoots.Length == 0 || Array.TrueForAll(_hudRoots, item => item == null))
            {
                var hud = new List<RectTransform>();
                RectTransform hp = FindNamed<RectTransform>(root, "PlayerHPText");
                RectTransform slots = FindNamed<RectTransform>(root, "CopyBoxContent");
                if (hp != null) hud.Add(hp);
                if (slots != null) hud.Add(slots);
                _hudRoots = hud.ToArray();
            }
        }

        private bool ValidateReferences()
        {
            bool linesValid = _dialogue != null && _bossAppearanceLine > 0 &&
                _blowAwayLine > _bossAppearanceLine && _bossAtBottomLine > _blowAwayLine &&
                _finalPlayerLine > _bossAtBottomLine && _finalPlayerLine < _dialogue.LineCount;
            if (!linesValid || _player == null || _playerBody == null || _playerPhysics == null ||
                !_playerBody.simulated || !_playerPhysics.enabled || _boss == null ||
                _boss.GetComponent<Rigidbody2D>() == null || _pointA == null || _pointB == null ||
                _pointC == null || _bottomCollider == null || !_bottomCollider.enabled ||
                _mainCamera == null || _pixelPerfectCamera == null || _panel == null || _dialogueText == null ||
                ((_door == null) != (_doorClosedPoint == null)))
            {
                if (!_reportedInvalidConfiguration)
                    Debug.LogError("BossStartController: 会話の行番号、Player、Boss、Point A/B/C、最下部Collider、PixelPerfectCamera、会話UI、扉の参照を確認する。", this);
                _reportedInvalidConfiguration = true;
                return false;
            }
            _reportedInvalidConfiguration = false;
            return true;
        }

        private void CaptureActors()
        {
            _originalPlayerPosition = _player.transform.position;
            _playerPhysicsEnabled = _playerPhysics.enabled;
            _playerSimulation = _playerBody.simulated;
            _originalCameraPosition = _mainCamera.transform.position;
            _cameraPosition = _originalCameraPosition;
            _originalAssetsPPU = _pixelPerfectCamera.assetsPPU;
            _originalPixelPerfectEnabled = _pixelPerfectCamera.enabled;
            _originalCameraSize = _mainCamera.orthographicSize;
            _originalCameraRect = _mainCamera.rect;
            if (_door != null) _originalDoorPosition = _door.position;
            _ownsActors = true;
        }

        private void CaptureUI()
        {
            _savedUI.Clear();
            SaveUI(_panel);
            SaveUI(_leftBar);
            SaveUI(_rightBar);
            if (_hudRoots != null) foreach (RectTransform root in _hudRoots) SaveUI(root);
            _defaultPortrait = _characterImage != null ? _characterImage.sprite : null;
            _dialogueText.text = string.Empty;
            _panel.anchoredPosition = _panelVisiblePosition + _panelHiddenOffset;
            _panel.gameObject.SetActive(false);
        }

        private void SaveUI(RectTransform root)
        {
            if (root == null || _savedUI.Exists(pose => pose.Root == root)) return;
            _savedUI.Add(new SavedUI(root));
        }

        private void SaveBehaviour(Behaviour component)
        {
            if (component == null || _savedBehaviours.Exists(item => item.Component == component)) return;
            _savedBehaviours.Add(new SavedBehaviour(component));
        }

        private void Suspend(Behaviour component)
        {
            if (component == null) return;
            SaveBehaviour(component);
            component.enabled = false;
        }

        private void HoldPlayer()
        {
            _playerPhysics.ResetAfterSpawn();
            _playerPhysics.enabled = false;
            _playerBody.simulated = false;
        }

        private static void SetPosition(Transform target, Rigidbody2D body, Vector3 position)
        {
            position.z = target.position.z;
            body.position = position;
            target.position = position;
        }

        private bool OwnsDialogue() => _dialogueModel != null && _dialogueModel.IsPlaying.Value &&
            _dialogueModel.CurrentDialogue == _dialogue;

        private static bool CanProgress() => Time.timeScale > 0f && PauseManager.CurrentMode != PauseMode.FullPause;
        private static float EaseOut(float value) => 1f - Mathf.Pow(1f - value, 3f);

        private static T FindNamed<T>(Transform root, string objectName) where T : Component
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == objectName && child.TryGetComponent<T>(out T component)) return component;
            }
            return null;
        }

        private void CancelIntro()
        {
            IsPlaying = false;
            _isWaitingForClick = false;
            _isTyping = false;
            if (_sequence != null) StopCoroutine(_sequence);
            _sequence = null;
            if (_ownsActors && OwnsDialogue()) this.SendCommand(new EndDialogueCommand());
            RestoreActors(false);
        }

        private void RestoreActors(bool completed)
        {
            // 完了済みのTriggerを破棄しても、戦闘中のBossの転移演出には触れない。
            if (!_ownsActors && !_waitingPrepared) return;
            _isFallZooming = false;
            RestoreAppearanceVisibility();
            if (_teleportEffect != null) _teleportEffect.Cancel();
            if (_ownsActors)
            {
                if (_player != null && _playerBody != null)
                {
                    if (!completed) SetPosition(_player.transform, _playerBody, _originalPlayerPosition);
                    if (_playerPhysics != null)
                    {
                        _playerPhysics.ResetAfterSpawn();
                        _playerPhysics.enabled = _playerPhysicsEnabled;
                    }
                    _playerBody.simulated = _playerSimulation;
                    PlayerRespawnController.ResetFollowers(_player.transform);
                }
                if (!completed)
                {
                    if (_pixelPerfectCamera != null)
                    {
                        _pixelPerfectCamera.assetsPPU = _originalAssetsPPU;
                        _pixelPerfectCamera.enabled = _originalPixelPerfectEnabled;
                    }
                    if (_mainCamera != null)
                    {
                        _mainCamera.orthographicSize = _originalCameraSize;
                        _mainCamera.rect = _originalCameraRect;
                        _mainCamera.transform.position = _originalCameraPosition;
                    }
                    if (_door != null) _door.position = _originalDoorPosition;
                }
                foreach (SavedUI pose in _savedUI)
                {
                    if (pose.Root == null) continue;
                    pose.Root.anchoredPosition = pose.Position;
                    pose.Root.gameObject.SetActive(pose.Active);
                }
                _savedUI.Clear();
                RestoreBehaviours(_savedBehaviours);
                _ownsActors = false;
                Physics2D.SyncTransforms();
            }
            if (_waitingPrepared)
            {
                if (_boss != null)
                {
                    if (!completed && _bossBody != null)
                        SetPosition(_boss.transform, _bossBody, _originalBossPosition);
                    if (_bossBody != null) _bossBody.simulated = _bossSimulation;
                    _boss.gameObject.SetActive(completed || _bossActive);
                    _boss.enabled = _bossEnabled;
                }
                RestoreBehaviours(_waitingBehaviours);
                _waitingPrepared = false;
            }
        }

        private void RestoreAppearanceVisibility()
        {
            if (_appearanceRenderers == null) return;
            for (int i = 0; i < _appearanceRenderers.Length; i++)
            {
                if (_appearanceRenderers[i] != null)
                    _appearanceRenderers[i].enabled = _appearanceVisibility[i];
            }
            _appearanceRenderers = null;
            _appearanceVisibility = null;
        }

        private void RestoreBehaviours(List<SavedBehaviour> states)
        {
            for (int i = states.Count - 1; i >= 0; i--)
            {
                if (!_isQuitting && states[i].Component != null)
                    states[i].Component.enabled = states[i].Enabled;
            }
            states.Clear();
        }

        private void OnDisable() => CancelIntro();
        private void OnDestroy() => CancelIntro();
        private void OnApplicationQuit() => _isQuitting = true;

        private void OnValidate()
        {
            _battleAssetsPixelsPerUnit = Mathf.Max(1, _battleAssetsPixelsPerUnit);
            _landingHeightTolerance = Mathf.Max(0.01f, _landingHeightTolerance);
            _fallTimeout = Mathf.Max(1f, _fallTimeout);
        }
    }
}
