// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: 確認コード中のPlayerToUnityBridge型変更4行。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 318 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Ending/Editor/EndingSequenceChecks.cs
// 帰属行: 4 / 322（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using System.IO;
using System.Linq;
using player;
using QFramework;
using Qframeworks.Enemy.Boss;
using QFrameworks.Dialogue;
using QFrameworks.GameSetup;
using QFrameworks.scene_transition;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace QFrameworks.Ending.Editor
{
    /// <summary>Integration checks using the actual scenes, without saving Play Mode changes.</summary>
    [InitializeOnLoad]
    public static class EndingSequenceChecks
    {
        private const string BossPath = "Assets/Scenes/Develop/takahashi/BossRoom.unity";
        private const string EndingPath = "Assets/Scenes/Game/EndingScene.unity";
        private const string Key = "EndingSequenceChecks.";
        private const string Report = "Logs/EndingSequenceChecks.txt";
        private static int _phase;
        private static double _phaseTime;
        private static double _startTime;
        private static BossDefeatController _defeat;
        private static BossController _boss;
//------ 私の担当範囲 BEGIN ------
        private static PlayerToUnityBridge _player;
//------ 私の担当範囲 END ------
        private static FootSwitchRoot _button;
        private static int _buttonTestStep;
        private static bool _endingDialogueObserved;
        private static bool _endingDialogueEnded;

        static EndingSequenceChecks()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += Update;
            Application.logMessageReceived += (message, stack, type) =>
            {
                if (SessionState.GetBool(Key + "running", false) &&
                    (type == LogType.Error || type == LogType.Exception) &&
                    stack.Contains("QFrameworks.Ending."))
                    SessionState.SetString(Key + "error", message);
            };
        }

        [MenuItem("Tools/Ending/Validate Scene Setup")]
        private static void ValidateSetup()
        {
            Directory.CreateDirectory("Logs");
            File.WriteAllText(Report, "Ending scene validation\n");
            ValidateScenes();
            Log("PASS: scene setup");
        }

        private static void ValidateScenes()
        {
            var scene = EditorSceneManager.OpenPreviewScene(BossPath);
            try
            {
                var defeat = FindInScene<BossDefeatController>(scene);
                Require(defeat != null, "BossRoom contains BossDefeatController");
                var data = new SerializedObject(defeat);
                foreach (string field in new[] { "_footButton", "_boss", "_defeatPoint", "_bossDialogue", "_playerDialogue" })
                    Require(data.FindProperty(field).objectReferenceValue != null, field + " is assigned");
                var button = (FootSwitchRoot)data.FindProperty("_footButton").objectReferenceValue;
                Require(button.GetComponent<Collider2D>().isTrigger, "FootButton uses trigger collider");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }

            scene = EditorSceneManager.OpenPreviewScene(EndingPath);
            try
            {
                var ending = FindInScene<EndingController>(scene);
                Require(ending != null, "EndingScene contains EndingController");
                var data = new SerializedObject(ending);
                Require(data.FindProperty("_illustration").objectReferenceValue != null, "ED sprite resolves");
                Require(data.FindProperty("_font").objectReferenceValue != null, "Japanese font resolves");
                Require(data.FindProperty("_endingDialogue").objectReferenceValue is DialogueData endingDialogue &&
                    endingDialogue.name == "13_EndingScene" && endingDialogue.LineCount > 0, "13_EndingScene resolves");
                Require(data.FindProperty("_dialogueSystemPrefab").objectReferenceValue != null, "DialogueSystem prefab resolves");
                Require(!string.IsNullOrWhiteSpace(data.FindProperty("_credits").stringValue), "Credits are set");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
            foreach (var path in new[] { BossPath, EndingPath, "Assets/Scenes/Game/TitleScene.unity" })
                Require(EditorBuildSettings.scenes.Any(s => s.enabled && s.path == path), "Build scene: " + path);
        }

        [MenuItem("Tools/Ending/Run Play Mode Integration Checks")]
        private static void Run()
        {
            ValidateSetup();
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Editor is not already playing");
            for (int i = 0; i < SceneManager.sceneCount; i++)
                Require(!SceneManager.GetSceneAt(i).isDirty, "Save open scenes before running integration checks");
            SessionState.SetString(Key + "previousStart", AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            SessionState.SetBool(Key + "running", true);
            SessionState.SetString(Key + "error", "");
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BossPath);
            EditorApplication.EnterPlaymode();
        }

        public static void RunBatch()
        {
            try { Run(); }
            catch (Exception e)
            {
                Log("BLOCKED/FAIL: " + e);
                EditorApplication.Exit(1);
            }
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (!SessionState.GetBool(Key + "running", false)) return;
            if (change == PlayModeStateChange.EnteredPlayMode)
            {
                _phase = 0;
                _buttonTestStep = 0;
                _endingDialogueObserved = _endingDialogueEnded = false;
                _phaseTime = _startTime = EditorApplication.timeSinceStartup;
            }
            if (change == PlayModeStateChange.EnteredEditMode)
            {
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(
                    SessionState.GetString(Key + "previousStart", ""));
                SessionState.SetBool(Key + "running", false);
                Log("Editor state restored; no Play Mode changes saved.");
                if (Application.isBatchMode)
                    EditorApplication.Exit(File.ReadAllText(Report).Contains("ALL PLAY MODE CHECKS PASSED") ? 0 : 1);
            }
        }

        private static void Update()
        {
            if (!SessionState.GetBool(Key + "running", false) || !EditorApplication.isPlaying ||
                EditorApplication.isCompiling) return;
            try
            {
                Require(string.IsNullOrEmpty(SessionState.GetString(Key + "error", "")),
                    "Ending logged an error: " + SessionState.GetString(Key + "error", ""));
                Require(EditorApplication.timeSinceStartup - _startTime < 120, "Integration checks complete within 120 seconds");
                TickPlayMode();
            }
            catch (Exception e)
            {
                Log("FAIL: " + e);
                EditorApplication.ExitPlaymode();
            }
        }

        private static void TickPlayMode()
        {
            var architecture = GameArchitecture.Interface;
            var dialogue = architecture.GetModel<DialogueModel>();
            double elapsed = EditorApplication.timeSinceStartup - _phaseTime;
            switch (_phase)
            {
                case 0:
                    if (elapsed < 1) return;
                    _defeat = Object.FindFirstObjectByType<BossDefeatController>();
                    _boss = Object.FindFirstObjectByType<BossController>(FindObjectsInactive.Include);
//------ 私の担当範囲 BEGIN ------
                    _player = Object.FindFirstObjectByType<PlayerToUnityBridge>();
//------ 私の担当範囲 END ------
                    Require(_defeat != null && _boss != null && _player != null, "Boss scene actors are loaded");
                    // The introduction has its own tests; restore its waiting actors for battle setup.
                    Object.FindFirstObjectByType<BossStartController>().enabled = false;
                    _player.GetComponent<Rigidbody2D>().position = new Vector2(-18, 152);
                    _player.transform.position = new Vector3(-18, 152, 0);
                    Require(_boss.AdvanceFloor(2) && _boss.IsTeleporting, "Enter normal battle teleport");
                    Require(_defeat.TryBegin(), "Begin final sequence during normal teleport");
                    Require(!_boss.enabled && !_player.enabled, "Battle and player controls suspended");
                    Require(!_defeat.TryBegin(), "Repeated start rejected");
                    _defeat.enabled = false;
                    Require(_boss.enabled && _boss.GetComponent<Rigidbody2D>().simulated,
                        "Cancelling during teleport restores boss simulation");
                    Require(_player.enabled && !architecture.GetModel<PlayerModel>().IsLoading.Value,
                        "Cancelling restores player input");
                    _defeat.enabled = true;
                    Require(_boss.TryStartAction(BossAction.Attack), "Enter boss attack");
                    Require(_defeat.TryBegin(), "Begin final sequence during attack");
                    _defeat.enabled = false;
                    _defeat.enabled = true;
                    architecture.SendCommand(new DamageBossCommand(_boss.Model, _boss.Model.CurrentHP.Value));
                    Require(_boss.Model.IsDead, "Boss begins in temporary-death state");
                    var data = new SerializedObject(_defeat);
                    _button = (FootSwitchRoot)data.FindProperty("_footButton").objectReferenceValue;
                    PlacePlayer(_button.transform.position + Vector3.up * 0.7f);
                    Advance();
                    break;
                case 1:
                    if (_buttonTestStep == 0)
                    {
                        if (!_button.IsOn.Value) return;
                        Require(!_defeat.IsPlaying && !dialogue.IsPlaying.Value && _player.enabled,
                            "Initial contact does not freeze player or start dialogue");
                        PlacePlayer(_button.transform.position + new Vector3(-3, 0.7f, 0));
                        _buttonTestStep = 1;
                        _phaseTime = EditorApplication.timeSinceStartup;
                        return;
                    }
                    if (_buttonTestStep == 1)
                    {
                        if (elapsed < 0.3) return;
                        Require(!_defeat.IsPlaying && !dialogue.IsPlaying.Value && _player.enabled,
                            "Leaving before full press cancels the pending sequence");
                        PlacePlayer(_button.transform.position + Vector3.up * 0.7f);
                        _buttonTestStep = 2;
                        return;
                    }
                    if (!_defeat.IsPlaying || !dialogue.IsPlaying.Value) return;
                    Require(_player.transform.position.y - _button.transform.position.y < 0.6f,
                        "Player lands and fully presses the button before being frozen");
                    Require(dialogue.CurrentDialogue.name == "11_BossDefeat", "Boss dialogue plays first");
                    Log("PASS: contact waits for full press; leaving cancels; teleport/attack cancellation; duplicate guard");
                    Advance();
                    break;
                case 2:
                    if (elapsed < 6) return;
                    Require(_boss.Model.IsDead && !_boss.enabled, "Boss does not revive after revival delay");
                    Require(!_player.enabled && !_player.GetComponent<Rigidbody2D>().simulated, "Player stays frozen during dialogue");
                    architecture.SendCommand(new EndDialogueCommand());
                    Advance();
                    break;
                case 3:
                    if (!dialogue.IsPlaying.Value || dialogue.CurrentDialogue.name != "12_PlayerAfterBoss") return;
                    Require(!_boss.gameObject.activeSelf && _boss.Model.IsDead, "Death finishes before player dialogue");
                    Require(!_player.enabled, "Dialogue gap does not unlock player");
                    Log("PASS: no revival; death before player dialogue; input stays blocked");
                    architecture.SendCommand(new EndDialogueCommand());
                    Advance();
                    break;
                case 4:
                    var ending = Object.FindFirstObjectByType<EndingController>();
                    if (ending == null) return;
//------ 私の担当範囲 BEGIN ------
                    Require(Object.FindFirstObjectByType<PlayerToUnityBridge>() == null, "Persistent gameplay is hidden in ED");
//------ 私の担当範囲 END ------
                    var settings = new SerializedObject(ending);
                    settings.FindProperty("_illustrationDuration").floatValue = 0.2f;
                    settings.FindProperty("_scrollSpeed").floatValue = 1800f;
                    settings.FindProperty("_afterCreditsDelay").floatValue = 0.1f;
                    settings.ApplyModifiedPropertiesWithoutUndo();
                    Advance();
                    break;
                case 5:
                    if (SceneManager.GetActiveScene().name == "EndingScene" && !_endingDialogueEnded)
                    {
                        if (!_endingDialogueObserved)
                        {
                            if (!dialogue.IsPlaying.Value) return;
                            Require(dialogue.CurrentDialogue.name == "13_EndingScene", "ED plays 13_EndingScene");
                            _endingDialogueObserved = true;
                            _phaseTime = EditorApplication.timeSinceStartup;
                            return;
                        }
                        if (elapsed < 1) return;
                        var endingController = Object.FindFirstObjectByType<EndingController>();
                        var illustration = endingController.transform.Find("EndingCanvas/Illustration");
                        Require(illustration.gameObject.activeSelf && illustration.GetComponent<CanvasGroup>().alpha == 1,
                            "Illustration remains visible after minimum duration while dialogue plays");
                        Require(!endingController.transform.Find("EndingCanvas/Credits").gameObject.activeSelf,
                            "Credits do not start during ED dialogue");
                        var dialogueCanvas = endingController.transform.Find("EndingDialogueSystem")
                            .GetComponentInChildren<Canvas>();
                        Require(dialogueCanvas.sortingOrder > illustration.GetComponentInParent<Canvas>().sortingOrder,
                            "DialogueSystem draws in front of the illustration");
                        if (!dialogue.IsLastLine())
                        {
                            architecture.SendCommand(new NextDialogueCommand());
                            _phaseTime = EditorApplication.timeSinceStartup;
                            return;
                        }
                        architecture.SendCommand(new EndDialogueCommand());
                        _endingDialogueEnded = true;
                        Log("PASS: ED illustration and DialogueSystem overlap; all lines finish before credits");
                    }
                    if (SceneManager.GetActiveScene().name != "TitleScene") return;
                    Require(Object.FindFirstObjectByType<GameSetupController>(FindObjectsInactive.Include) == null,
                        "Old GameSetup destroyed before title activation");
                    Require(PauseManager.CanPlayerInput && !architecture.GetModel<PlayerModel>().IsLoading.Value &&
                        Time.timeScale == 1, "Title has no lingering input/loading/time lock");
                    Require(!dialogue.IsPlaying.Value, "Dialogue state released");
                    Log("PASS: illustration and credits complete; TitleScene loads with clean gameplay state");
                    var title = Object.FindFirstObjectByType<TitleController>();
                    string firstScene = new SerializedObject(title).FindProperty("firstSceneName").stringValue;
                    Require(architecture.SendCommand(new LoadSceneCommand(firstScene)) != null, "Restart scene can load");
                    Advance();
                    break;
                case 6:
                    if (elapsed < 1 || SceneManager.GetActiveScene().name == "TitleScene") return;
//------ 私の担当範囲 BEGIN ------
                    var newPlayer = Object.FindFirstObjectByType<PlayerToUnityBridge>();
//------ 私の担当範囲 END ------
                    Require(newPlayer != null && newPlayer.enabled && newPlayer.GetComponent<Rigidbody2D>().simulated,
                        "Restart creates a controllable player");
                    Log("PASS: restart after ending. ALL PLAY MODE CHECKS PASSED.");
                    EditorApplication.ExitPlaymode();
                    _phase = 7;
                    break;
            }
        }

        private static void Advance() { _phase++; _phaseTime = EditorApplication.timeSinceStartup; }
        private static void PlacePlayer(Vector3 position)
        {
            _player.GetComponent<PlayerPhysics>().ResetAfterSpawn();
            _player.GetComponent<Rigidbody2D>().position = position;
            _player.transform.position = position;
            Physics2D.SyncTransforms();
        }
        private static T FindInScene<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).FirstOrDefault();
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
        private static void Log(string text)
        {
            File.AppendAllText(Report, text + "\n");
            Debug.Log("[Ending checks] " + text);
        }
    }
}
