// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: 読込状態通知の追加とusing等の5行。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 300 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/scene transition/AreaTransitionController.cs
// 帰属行: 5 / 305（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が7/305（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections;
using System.Collections.Generic;
//------ 私の担当範囲 BEGIN ------
using player;
//------ 私の担当範囲 END ------
using QFramework;
using QFrameworks.Dialogue;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace QFrameworks.scene_transition
{
    public class AreaTransitionController : MonoBehaviour, IController
    {
        [SerializeField] private AreaTransitionView _view;
        [FormerlySerializedAs("_fadeDuration")]
        [SerializeField, Min(0f)] private float _fadeOutDuration = 0.5f;
        [SerializeField, Min(0f)] private float _fadeInDuration = 0.5f;

        private static AreaTransitionController _instance;

        private IUnRegister _transitionEventRegistration;
        private bool _isTransitioning;
        public bool IsTransitioning => _isTransitioning;

        public IArchitecture GetArchitecture()
        {
            return GameArchitecture.Interface;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            // A child of GameSetup is persisted by its root; retain standalone support.
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
            _transitionEventRegistration = this.RegisterEvent<AreaTransitionRequestedEvent>(OnTransitionRequested);
        }

        private void OnDestroy()
        {
            if (_instance != this)
            {
                return;
            }

            _transitionEventRegistration?.UnRegister();
            _instance = null;
        }

        private void OnTransitionRequested(AreaTransitionRequestedEvent transitionEvent)
        {
            if (_isTransitioning)
            {
                return;
            }

            StartCoroutine(TransitionCoroutine(transitionEvent));
        }

        private IEnumerator TransitionCoroutine(AreaTransitionRequestedEvent transitionEvent)
        {
            _isTransitioning = true;
//------ 私の担当範囲 BEGIN ------
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsloadingCommand(_isTransitioning));
            
//------ 私の担当範囲 END ------
            GameArchitecture.Interface.SendCommand(new EndDialogueCommand());
            GameArchitecture.Interface.SendEvent(new CameraSceneTransitionStartedEvent());

            if (_view != null)
            {
                yield return _view.FadeOut(_fadeOutDuration);
            }

            SaveActiveAreaState();

            AsyncOperation loadOperation = GameArchitecture.Interface.SendCommand(
                new LoadSceneCommand(transitionEvent.TargetScenePath.Value));

            if (loadOperation == null)
            {
                Debug.LogError(
                    $"Scene '{transitionEvent.TargetScenePath.Value}' のロードを開始できませんでした。",
                    this);

                // Loading did not begin; resume the Camera against the original Scene.
                GameArchitecture.Interface.SendEvent(new CameraSceneReadyEvent(SceneManager.GetActiveScene()));

                if (_view != null)
                {
                    yield return _view.FadeIn(_fadeInDuration);
                }

                _isTransitioning = false;
//------ 私の担当範囲 BEGIN ------
                GameArchitecture.Interface.SendCommand(new ChangePlayerIsloadingCommand(_isTransitioning));
//------ 私の担当範囲 END ------
                yield break;
            }

            while (!loadOperation.isDone)
            {
                yield return null;
            }

            PlacePlayer(transitionEvent.SourceScenePath.Value);
            RestoreActiveAreaState();
            GameArchitecture.Interface.SendEvent(new CameraSceneReadyEvent(SceneManager.GetActiveScene()));

            if (_view != null)
            {
                yield return _view.FadeIn(_fadeInDuration);
            }

            _isTransitioning = false;
//------ 私の担当範囲 BEGIN ------
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsloadingCommand(_isTransitioning));
//------ 私の担当範囲 END ------
        }

        private void SaveActiveAreaState()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            AreaStateModel areaStateModel = this.GetModel<AreaStateModel>();
            HashSet<string> stateIds = new HashSet<string>();

            foreach (MonoBehaviour behaviour in FindAreaBehaviours(activeScene))
            {
                if (!(behaviour is IAreaStateful stateful))
                {
                    continue;
                }

                if (!TryRegisterStateId(stateful, behaviour, stateIds, activeScene.name))
                {
                    continue;
                }

                areaStateModel.SaveState(activeScene.name, stateful.StateId, stateful.CaptureState());
            }
        }

        private void RestoreActiveAreaState()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            AreaStateModel areaStateModel = this.GetModel<AreaStateModel>();
            HashSet<string> stateIds = new HashSet<string>();

            foreach (MonoBehaviour behaviour in FindAreaBehaviours(activeScene))
            {
                if (!(behaviour is IAreaStateful stateful))
                {
                    continue;
                }

                if (!TryRegisterStateId(stateful, behaviour, stateIds, activeScene.name))
                {
                    continue;
                }

                if (areaStateModel.TryGetState(activeScene.name, stateful.StateId, out object state))
                {
                    stateful.RestoreState(state);
                }
            }
        }

        private static IEnumerable<MonoBehaviour> FindAreaBehaviours(Scene scene)
        {
            MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour.gameObject.scene == scene)
                {
                    yield return behaviour;
                }
            }
        }

        private static bool TryRegisterStateId(
            IAreaStateful stateful,
            MonoBehaviour behaviour,
            HashSet<string> stateIds,
            string sceneName)
        {
            if (string.IsNullOrWhiteSpace(stateful.StateId))
            {
                Debug.LogError($"{behaviour.name}: StateIDが設定されていません。", behaviour);
                return false;
            }

            if (stateIds.Add(stateful.StateId))
            {
                return true;
            }

            Debug.LogError(
                $"Scene '{sceneName}' 内でStateID '{stateful.StateId}'が重複しています。",
                behaviour);
            return false;
        }

        private static void PlacePlayer(string sourceScenePath)
        {
            AreaPortal destinationPortal = FindDestinationPortal(sourceScenePath);
            if (destinationPortal == null)
            {
                return;
            }

            AreaSpawnPoint spawnPoint = destinationPortal.SpawnPoint;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("遷移先SceneにPlayerタグを持つオブジェクトが見つかりません。");
                return;
            }

            var respawn = player.GetComponent<player.PlayerRespawnController>();
            if (respawn != null)
            {
                // Camera is initialized by CameraSceneReadyEvent after area restoration.
                respawn.SpawnAt(spawnPoint, false);
                return;
            }

            player.transform.SetPositionAndRotation(
                spawnPoint.transform.position,
                spawnPoint.transform.rotation);

            Rigidbody2D rigidbody = player.GetComponent<Rigidbody2D>();
            if (rigidbody != null)
            {
                rigidbody.linearVelocity = Vector2.zero;
            }

            Physics2D.SyncTransforms();
            // Retain placement support for a tagged object without the normal PlayerController.
            var physics = player.GetComponent<player.PlayerPhysics>();
            if (physics != null) physics.ResetAfterSpawn();
            global::player.PlayerRespawnController.ResetFollowers(player.transform);
            Scene scene = SceneManager.GetActiveScene();
            GameArchitecture.Interface.SendCommand(new player.RecordPlayerSpawnCommand(
                new player.PlayerSpawnRecord(scene.path, scene.handle,
                    spawnPoint.transform.position, spawnPoint.transform.rotation)));
        }

        private static AreaPortal FindDestinationPortal(string sourceScenePath)
        {
            AreaPortal matchedPortal = null;
            Scene activeScene = SceneManager.GetActiveScene();
            AreaPortal[] portals = FindObjectsByType<AreaPortal>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (AreaPortal portal in portals)
            {
                if (portal.gameObject.scene != activeScene ||
                    portal.TargetScene == null ||
                    portal.TargetScene.ScenePath != sourceScenePath)
                {
                    continue;
                }

                if (matchedPortal != null)
                {
                    Debug.LogError(
                        $"Scene '{activeScene.name}' 内に、遷移先が'{sourceScenePath}'のAreaPortalが複数あります。",
                        portal);
                    return null;
                }

                matchedPortal = portal;
            }

            if (matchedPortal == null)
            {
                Debug.LogError(
                    $"Scene '{activeScene.name}' に、遷移先が'{sourceScenePath}'のAreaPortalが見つかりません。");
                return null;
            }

            if (matchedPortal.SpawnPoint == null)
            {
                Debug.LogError($"{matchedPortal.name}: SpawnPointが設定されていません。", matchedPortal);
                return null;
            }

            if (!matchedPortal.SpawnPoint.transform.IsChildOf(matchedPortal.transform))
            {
                Debug.LogError(
                    $"{matchedPortal.name}: SpawnPointはAreaPortalの子オブジェクトを指定してください。",
                    matchedPortal);
                return null;
            }

            return matchedPortal;
        }
    }
}
