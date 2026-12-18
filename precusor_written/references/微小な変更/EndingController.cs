// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: PlayerToUnityBridgeの検索型変更1行。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 259 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Ending/EndingController.cs
// 帰属行: 1 / 260（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が2/260（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections;
using System.Collections.Generic;
using player;
using QFramework;
using QFrameworks.Dialogue;
using QFrameworks.GameSetup;
using QFrameworks.scene_transition;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace QFrameworks.Ending
{
    /// <summary>Standalone ending scene. UI is generated from these Inspector settings.</summary>
    [DisallowMultipleComponent]
    public sealed class EndingController : MonoBehaviour, IController
    {
        [Header("EDイラスト")]
        [SerializeField] private Sprite _illustration;
        [SerializeField, Min(0f)] private float _illustrationDuration = 7f;
        [SerializeField, Min(0f)] private float _fadeDuration = 1.5f;

        [Header("イラスト表示中の会話")]
        [SerializeField] private DialogueData _endingDialogue;
        [SerializeField] private GameObject _dialogueSystemPrefab;
        [SerializeField, Min(0f)] private float _dialogueExitDelay = 0.5f;

        [Header("エンドロール（本文は仮。制作メンバーに差し替える）")]
        [SerializeField] private TMP_FontAsset _font;
        [SerializeField, TextArea(12, 35)] private string _credits =
            "Minge Summer 2026\nTeam 1\n\n\nSTAFF\n\n企画\n［名前］\n\nプログラム\n［名前］\n\nイラスト・デザイン\n［名前］\n\nサウンド\n［名前］\n\n\nSPECIAL THANKS\nプレイしてくださった皆さま\n\n\nThank you for playing!";
        [SerializeField, Min(1f)] private float _fontSize = 42f;
        [SerializeField, Min(1f), Tooltip("Canvas基準の1秒あたりの移動量。")]
        private float _scrollSpeed = 75f;
        [SerializeField, Min(0f)] private float _afterCreditsDelay = 2f;
        [SerializeField] private string _titleScene = "TitleScene";

        private readonly List<(GameObject root, bool active)> _gameplayRoots = new();
        private Canvas _canvas;
        private CanvasGroup _illustrationGroup;
        private CanvasGroup _black;
        private RectTransform _creditsRect;
        private TMP_Text _creditsText;
        private GameObject _endingCamera;
        private AsyncOperation _titleLoad;
        private bool _returningToTitle;
        private GameObject _dialogueRoot;
        private DialogueModel _dialogueModel;

        public bool HasFinishedCredits { get; private set; }
        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void Awake()
        {
            // GameSetup (including Player, camera and HUD) survives a Single scene load.
            foreach (var setup in FindObjectsByType<GameSetupController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                HideGameplayRoot(setup.gameObject);
//------ 私の担当範囲 BEGIN ------
            foreach (var player in FindObjectsByType<PlayerToUnityBridge>(FindObjectsSortMode.None))
//------ 私の担当範囲 END ------
                HideGameplayRoot(player.gameObject);

            BuildPresentation();
        }

        private void HideGameplayRoot(GameObject root)
        {
            if (root == gameObject || _gameplayRoots.Exists(item => item.root == root)) return;
            _gameplayRoots.Add((root, root.activeSelf));
            root.SetActive(false);
        }

        private void BuildPresentation()
        {
            // Keeps direct execution of EndingScene valid, without GameSetup or a gameplay camera.
            var cameraObject = new GameObject("EndingCamera", typeof(Camera), typeof(AudioListener));
            _endingCamera = cameraObject;
            cameraObject.transform.SetParent(transform, false);
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 0;
            camera.depth = 100;

            _canvas = EndingPresentation.CreateCanvas(transform, "EndingCanvas", 31000);
            EndingPresentation.CreateImage(_canvas.transform, "Background", Color.black);
            var illustration = EndingPresentation.CreateImage(_canvas.transform, "Illustration", Color.white);
            illustration.sprite = _illustration;
            illustration.preserveAspect = true;
            _illustrationGroup = illustration.gameObject.AddComponent<CanvasGroup>();
            _illustrationGroup.alpha = 0f;

            var textObject = new GameObject("Credits", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(_canvas.transform, false);
            _creditsText = textObject.GetComponent<TextMeshProUGUI>();
            _creditsText.font = _font != null ? _font : TMP_Settings.defaultFontAsset;
            _creditsText.text = _credits;
            _creditsText.fontSize = _fontSize;
            _creditsText.alignment = TextAlignmentOptions.Top;
            _creditsText.color = Color.white;
            _creditsText.raycastTarget = false;
            _creditsText.richText = true;
            _creditsRect = _creditsText.rectTransform;
            _creditsRect.anchorMin = new Vector2(0.1f, 0.5f);
            _creditsRect.anchorMax = new Vector2(0.9f, 0.5f);
            _creditsRect.pivot = new Vector2(0.5f, 1f);
            _creditsRect.sizeDelta = Vector2.zero;
            textObject.SetActive(false);

            var black = EndingPresentation.CreateImage(_canvas.transform, "Fade", Color.black);
            _black = black.gameObject.AddComponent<CanvasGroup>();
            _black.alpha = 1f;
            black.raycastTarget = true;
        }

        private IEnumerator Start()
        {
            if (_illustration == null || _endingDialogue == null || _endingDialogue.LineCount == 0 ||
                _dialogueSystemPrefab == null || string.IsNullOrWhiteSpace(_credits) ||
                string.IsNullOrWhiteSpace(_titleScene) || !Application.CanStreamedLevelBeLoaded(_titleScene))
            {
                Debug.LogError("EndingController: ED画像、会話データ、DialogueSystem prefab、クレジット、TitleSceneのScene List登録を確認してください。", this);
                enabled = false;
                yield break;
            }
            if (!CreateDialogueSystem())
            {
                enabled = false;
                yield break;
            }
            _black.alpha = 0;
            yield return EndingPresentation.Fade(_illustrationGroup, 1, _fadeDuration);
            float illustrationStarted = Time.unscaledTime;
            this.SendCommand(new StartDialogueCommand(_endingDialogue));
            if (!_dialogueModel.IsPlaying.Value || _dialogueModel.CurrentDialogue != _endingDialogue)
            {
                Debug.LogError("EndingController: ED会話を開始できませんでした。", this);
                enabled = false;
                yield break;
            }
            while (_dialogueModel.IsPlaying.Value && _dialogueModel.CurrentDialogue == _endingDialogue)
                yield return null;
            yield return new WaitForSecondsRealtime(_dialogueExitDelay);
            _dialogueRoot.SetActive(false);
            float remaining = _illustrationDuration - (Time.unscaledTime - illustrationStarted);
            if (remaining > 0f) yield return new WaitForSecondsRealtime(remaining);
            yield return EndingPresentation.Fade(_illustrationGroup, 0, _fadeDuration);
            _illustrationGroup.gameObject.SetActive(false);

            _creditsRect.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            _creditsRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _creditsText.preferredHeight);
            _creditsText.ForceMeshUpdate();
            float canvasHeight = ((RectTransform)_canvas.transform).rect.height;
            float creditsHeight = _creditsRect.rect.height;
            float y = -canvasHeight * 0.5f - 30f;
            _creditsRect.anchoredPosition = new Vector2(0, y);
            // Finish only when the last line has passed the top, independent of text length.
            while (y - creditsHeight < ((RectTransform)_canvas.transform).rect.height * 0.5f + 30f)
            {
                y += Mathf.Max(1f, _scrollSpeed) * Time.unscaledDeltaTime;
                _creditsRect.anchoredPosition = new Vector2(0, y);
                yield return null;
            }
            HasFinishedCredits = true;
            yield return new WaitForSecondsRealtime(_afterCreditsDelay);
            yield return EndingPresentation.Fade(_black, 1, _fadeDuration);
            yield return ReturnToTitle();
        }

        private bool CreateDialogueSystem()
        {
            _dialogueModel = this.GetModel<DialogueModel>();
            _dialogueRoot = Instantiate(_dialogueSystemPrefab, transform, false);
            _dialogueRoot.name = "EndingDialogueSystem";
            var controller = _dialogueRoot.GetComponentInChildren<DialogueController>(true);
            if (controller == null || !controller.isActiveAndEnabled)
            {
                Debug.LogError("EndingController: prefabに有効なDialogueControllerがありません。", this);
                return false;
            }
            foreach (var canvas in _dialogueRoot.GetComponentsInChildren<Canvas>(true))
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = _canvas.sortingOrder + 1;
                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1920, 1080);
                    scaler.matchWidthOrHeight = 0.5f;
                }
                // The regular prefab also contains HP/clipboard HUD; ED uses only dialogue UI.
                foreach (Transform child in canvas.transform)
                    if (child.name != "TextBoxContent" && child.name != "LightBlackBar" &&
                        child.name != "LeftBlackBar" && child.name != "RightBlackBar")
                        child.gameObject.SetActive(false);
            }
            return true;
        }

        private IEnumerator ReturnToTitle()
        {
            var operation = this.SendCommand(new LoadSceneCommand(_titleScene));
            if (operation == null) yield break;
            _titleLoad = operation;
            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f) yield return null;

            _returningToTitle = true;
            // Destroy before title Awake so its audio singleton and the next game's GameSetup
            // can initialize. Merely leaving the old root inactive would reject the new root.
            foreach (var entry in _gameplayRoots)
                if (entry.root != null) Destroy(entry.root);
            _gameplayRoots.Clear();
            yield return null;
            ResetTransientState();
            operation.allowSceneActivation = true;
            yield return operation;
        }

        private void ResetTransientState()
        {
            this.SendCommand(new EndDialogueCommand());
            PauseManager.ReleaseFullPause(PauseReason.SettingsMenu);
            PauseManager.ReleaseFullPause(PauseReason.Dialogue);
            PauseManager.ReleasePlayerInputPause(PauseReason.SettingsMenu);
            this.SendCommand(new ChangePlayerIsloadingCommand(false));
            this.SendCommand(new SetPlayerRespawningCommand(false));
            this.SendCommand(new SetDamageInvincibleCommand(false));
            this.SendCommand(new ChangePlayerIsMovingCommand(false));
            this.SendCommand(new ChangePlayerIsGroundCommand(false));
            this.SendCommand(new ResetCameraModeCommand());
            this.SendCommand(new SetCurrentHPCommand(this.GetModel<PlayerModel>().MaxHP.Value));
            this.GetModel<AreaStateModel>().ClearAllStates();
            var clipboard = this.GetModel<ClipBoardModel>();
            for (int i = 0; i < clipboard.SlotCount.Value; i++)
            {
                clipboard.SetCurrentData(null);
                clipboard.StepSelection(1);
            }
            clipboard.StepSelection(-clipboard.SelectedSlotIndex.Value);
            Time.timeScale = 1f;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            if (_dialogueModel != null && _dialogueModel.IsPlaying.Value &&
                _dialogueModel.CurrentDialogue == _endingDialogue)
                this.SendCommand(new EndDialogueCommand());
            if (_dialogueRoot != null) _dialogueRoot.SetActive(false);
            if (_titleLoad != null) _titleLoad.allowSceneActivation = true;
            if (_canvas != null) _canvas.gameObject.SetActive(false);
            if (_endingCamera != null) _endingCamera.SetActive(false);
            if (_returningToTitle) return;
            foreach (var entry in _gameplayRoots)
                if (entry.root != null) entry.root.SetActive(entry.active);
            _gameplayRoots.Clear();
        }
    }
}
