// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: PlayerToUnityBridgeへの参照型変更のみ。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 333 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Dialogue/DialogueDirectionController.cs
// 帰属行: 4 / 337（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using System.Collections.Generic;
using Cinemachine;
using player;
using QFramework;
using QFrameworks.SE;
using Qframeworks.Enemy.Boss;
using UnityEngine;

namespace QFrameworks.Dialogue
{
    /// <summary>通常のDialogueTriggerに追加する、行単位のカメラ・SE演出。</summary>
    [DefaultExecutionOrder(210)]
    [DisallowMultipleComponent]
    public sealed class DialogueDirectionController : MonoBehaviour, IController
    {
        [Serializable]
        private sealed class LineDirection
        {
            [SerializeField, Min(0), Tooltip("先頭行は0。同じ行番号は一つだけ設定する。")]
            private int _lineIndex;
            [SerializeField, Tooltip("この行に入った時のXY座標へ移動する。空欄なら直前の位置を維持する。")]
            private Transform _cameraTarget;
            [SerializeField, Min(0f), Tooltip("移動時間。0ならそのフレームで移動する。")]
            private float _moveDuration = 0.5f;
            [SerializeField, Tooltip("SERegisterに登録したID。空欄なら再生しない。")]
            private string _soundId;

            public int LineIndex => _lineIndex;
            public Transform CameraTarget => _cameraTarget;
            public float MoveDuration => _moveDuration;
            public string SoundId => _soundId;
        }

        [Header("対象の会話")]
        [SerializeField, Tooltip("同じGameObjectのDialogueTriggerに設定したDialogueDataを指定する。")]
        private DialogueData _dialogue;
        [SerializeField, Tooltip("＋で項目を追加する。演出する行だけ設定する。重複した行番号は先頭の設定を使用する。")]
        private List<LineDirection> _directions = new List<LineDirection>();

        [Header("Camera（空欄なら実行中のPlayerから取得）")]
        [SerializeField] private Camera _mainCamera;
//------ 私の担当範囲 BEGIN ------
        [SerializeField, Tooltip("会話終了時の追従先。空欄ならPlayerToUnityBridgeから取得する。")]
//------ 私の担当範囲 END ------
        private Transform _returnTarget;
        [SerializeField, Tooltip("空欄なら、このSceneのCameraBoundaryを取得する。")]
        private CameraBoundary _cameraBoundary;
        [SerializeField, Min(0f)] private float _returnDuration = 0.5f;

        private DialogueModel _model;
        private PlayerModel _playerModel;
        private IUnRegister _playingRegistration;
        private IUnRegister _lineRegistration;
        private IUnRegister _loadingRegistration;
        private IUnRegister _respawningRegistration;
        private IUnRegister _transitionRegistration;
        private CameraController _cameraController;
        private CinemachineBrain _brain;
        private bool _restoreController;
        private bool _restoreBrain;
        private bool _isDirecting;
        private bool _ownsCamera;
        private bool _isMoving;
        private bool _isReturning;
        private bool _isQuitting;
        private int _lastLineIndex = -1;
        private Vector3 _position;
        private Vector3 _originalPosition;
        private Vector3 _moveStart;
        private Vector3 _destination;
        private float _elapsed;
        private float _duration;
        private readonly Queue<string> _pendingSounds = new Queue<string>();

        public bool IsControllingCamera => _ownsCamera;
        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void OnEnable()
        {
            _model = this.GetModel<DialogueModel>();
            _playerModel = this.GetModel<PlayerModel>();
            _lineRegistration = _model.CurrentLineIndex.Register(OnLineChanged);
            _loadingRegistration = _playerModel.IsLoading.Register(OnPlayerUnavailable);
            _respawningRegistration = _playerModel.IsRespawning.Register(OnPlayerUnavailable);
            _transitionRegistration = this.RegisterEvent<CameraSceneTransitionStartedEvent>(OnTransitionStarted);
            // BeginはLine=0を設定してからIsPlaying=trueにする。初行はここからも評価する。
            _playingRegistration = _model.IsPlaying.RegisterWithInitValue(OnPlayingChanged);
        }

        private bool MatchesDialogue() => _dialogue != null && _model != null &&
            _model.IsPlaying.Value && _model.CurrentDialogue == _dialogue;

        private void OnPlayingChanged(bool isPlaying)
        {
            if (isPlaying && MatchesDialogue())
            {
                if (_playerModel.IsLoading.Value || _playerModel.IsRespawning.Value) return;
                foreach (BossStartController intro in FindObjectsByType<BossStartController>(FindObjectsSortMode.None))
                {
                    if (!intro.IsPlaying) continue;
                    Debug.LogWarning("DialogueDirectionController: BossStartControllerが演出中の会話には併用しない。", this);
                    StopImmediately();
                    return;
                }
                _isDirecting = true;
                _isReturning = false;
                _lastLineIndex = -1;
                OnLineChanged(_model.CurrentLineIndex.Value);
                return;
            }
            _isDirecting = false;
            _lastLineIndex = -1;
            _pendingSounds.Clear();
            if (!_ownsCamera) return;
            if (_playerModel.IsLoading.Value || _playerModel.IsRespawning.Value ||
                _model.IsPlaying.Value)
            {
                RestoreCamera();
                return;
            }
            _isReturning = true;
            BeginMove(_returnTarget != null ? _returnTarget.position : _originalPosition, _returnDuration);
        }

        private void OnLineChanged(int lineIndex)
        {
            if (!_isDirecting || !MatchesDialogue() || lineIndex < 0 ||
                lineIndex >= _dialogue.LineCount || lineIndex == _lastLineIndex) return;
            _lastLineIndex = lineIndex;
            // 次の行に移ったら、前の移動途中でもその時点の位置を維持する。
            _isMoving = false;
            if (_directions == null) return;
            foreach (LineDirection direction in _directions)
            {
                if (direction == null || direction.LineIndex != lineIndex) continue;
                if (direction.CameraTarget != null && (_ownsCamera || TryAcquireCamera()))
                {
                    BeginMove(direction.CameraTarget.position, direction.MoveDuration);
                }
                if (!string.IsNullOrWhiteSpace(direction.SoundId))
                {
                    _pendingSounds.Enqueue(direction.SoundId);
                    PlayPendingSounds();
                }
                break;
            }
        }

        private bool TryAcquireCamera()
        {
            ResolveCameraReferences();
            if (_mainCamera == null || !_mainCamera.isActiveAndEnabled || !_mainCamera.orthographic)
            {
                Debug.LogWarning("DialogueDirectionController: 有効なOrthographic Cameraを指定する。", this);
                return false;
            }
            foreach (DialogueDirectionController director in FindObjectsByType<DialogueDirectionController>(FindObjectsSortMode.None))
            {
                if (director == this || !director._ownsCamera || director._mainCamera != _mainCamera) continue;
                Debug.LogWarning("DialogueDirectionController: 同じCameraを操作する演出を重複させない。", this);
                return false;
            }
            _position = _mainCamera.transform.position;
            _originalPosition = _position;
            _cameraController = _mainCamera.GetComponent<CameraController>();
            _restoreController = _cameraController != null && _cameraController.enabled;
            if (_cameraController != null) _cameraController.enabled = false;
            // CameraController.OnDisableによるBrain復帰の後に保存する。
            _brain = _mainCamera.GetComponent<CinemachineBrain>();
            _restoreBrain = _brain != null && _brain.enabled;
            if (_brain != null) _brain.enabled = false;
            _ownsCamera = true;
            return true;
        }

        private void ResolveCameraReferences()
        {
//------ 私の担当範囲 BEGIN ------
            PlayerToUnityBridge player = _mainCamera != null
                ? _mainCamera.GetComponentInParent<PlayerToUnityBridge>() : null;
//------ 私の担当範囲 END ------
            if (player == null)
            {
//------ 私の担当範囲 BEGIN ------
                foreach (PlayerToUnityBridge candidate in FindObjectsByType<PlayerToUnityBridge>(FindObjectsSortMode.None))
//------ 私の担当範囲 END ------
                {
                    if (!candidate.CompareTag("Player")) continue;
                    player = candidate;
                    break;
                }
            }
            if (_returnTarget == null && player != null) _returnTarget = player.transform;
            if (_mainCamera == null || !_mainCamera.gameObject.activeInHierarchy)
            {
                _mainCamera = player != null ? player.GetComponentInChildren<Camera>() : Camera.main;
            }
            if (_cameraBoundary == null || !_cameraBoundary.isActiveAndEnabled ||
                _cameraBoundary.gameObject.scene != gameObject.scene)
            {
                _cameraBoundary = null;
                foreach (CameraBoundary boundary in FindObjectsByType<CameraBoundary>(FindObjectsSortMode.None))
                {
                    if (!boundary.isActiveAndEnabled || boundary.gameObject.scene != gameObject.scene) continue;
                    _cameraBoundary = boundary;
                    break;
                }
            }
        }

        private void BeginMove(Vector3 destination, float duration)
        {
            destination.z = _originalPosition.z;
            _destination = destination;
            _moveStart = _position;
            _elapsed = 0f;
            _duration = Mathf.Max(0f, duration);
            _isMoving = true;
        }

        private void LateUpdate()
        {
            if (_isDirecting && !MatchesDialogue())
            {
                OnPlayingChanged(false);
            }
            if (_isReturning && _model.IsPlaying.Value && !MatchesDialogue())
            {
                StopImmediately();
            }
            PlayPendingSounds();
            if (!_ownsCamera) return;
            if (_mainCamera == null || !_mainCamera.gameObject.activeInHierarchy ||
                _playerModel.IsLoading.Value || _playerModel.IsRespawning.Value)
            {
                StopImmediately();
                return;
            }
            bool canProgress = CanProgress();
            Vector3 desired = _position;
            if (canProgress && _isMoving)
            {
                _elapsed += Time.deltaTime;
                float t = _duration <= 0f ? 1f : Mathf.Clamp01(_elapsed / _duration);
                if (_isReturning && _returnTarget != null)
                {
                    _destination = _returnTarget.position;
                    _destination.z = _originalPosition.z;
                }
                desired = Vector3.Lerp(_moveStart, _destination, 1f - Mathf.Pow(1f - t, 3f));
                if (t >= 1f) _isMoving = false;
            }
            if (canProgress)
            {
                if (_cameraBoundary == null ||
                    _cameraBoundary.TryConstrainMovement(_position, desired, _mainCamera, out desired))
                {
                    _position = desired;
                }
            }
            // Playerの子であっても、Pauseや位置維持中は親の移動に引きずられない。
            _mainCamera.transform.position = _position;
            if (canProgress && _isReturning && !_isMoving) RestoreCamera();
        }

        private static bool CanProgress() => Time.timeScale > 0f && PauseManager.CurrentMode != PauseMode.FullPause;

        private void PlayPendingSounds()
        {
            if (!_isDirecting || !MatchesDialogue() || !CanProgress()) return;
            while (_pendingSounds.Count > 0)
            {
                this.SendCommand(new PlaySoundCommand(_pendingSounds.Dequeue()));
            }
        }

        private void OnPlayerUnavailable(bool unavailable)
        {
            if (unavailable) StopImmediately();
        }

        private void OnTransitionStarted(CameraSceneTransitionStartedEvent sceneEvent) => StopImmediately();

        private void StopImmediately()
        {
            _isDirecting = false;
            _lastLineIndex = -1;
            _pendingSounds.Clear();
            RestoreCamera();
        }

        private void RestoreCamera()
        {
            _isMoving = false;
            _isReturning = false;
            if (!_ownsCamera) return;
            _ownsCamera = false;
            if (_isQuitting) return;
            // Brainを先に戻すと、CameraController.OnEnableが正しい復帰状態を保存する。
            if (_brain != null) _brain.enabled = _restoreBrain;
            if (_cameraController != null) _cameraController.enabled = _restoreController;
            _brain = null;
            _cameraController = null;
        }

        private void OnDisable()
        {
            _playingRegistration?.UnRegister();
            _lineRegistration?.UnRegister();
            _loadingRegistration?.UnRegister();
            _respawningRegistration?.UnRegister();
            _transitionRegistration?.UnRegister();
            _playingRegistration = null;
            _lineRegistration = null;
            _loadingRegistration = null;
            _respawningRegistration = null;
            _transitionRegistration = null;
            StopImmediately();
        }

        private void OnApplicationQuit() => _isQuitting = true;

        private void OnValidate()
        {
            _returnDuration = Mathf.Max(0f, _returnDuration);
            if (_directions == null) return;
            var lineIndices = new HashSet<int>();
            foreach (LineDirection direction in _directions)
            {
                if (direction == null) continue;
                if (!lineIndices.Add(direction.LineIndex))
                {
                    Debug.LogWarning($"DialogueDirectionController: Line {direction.LineIndex}が重複している。先頭の設定を使用する。", this);
                }
                if (_dialogue != null && direction.LineIndex >= _dialogue.LineCount)
                {
                    Debug.LogWarning($"DialogueDirectionController: Line {direction.LineIndex}はDialogueDataの行数を超えている。", this);
                }
            }
        }
    }
}
