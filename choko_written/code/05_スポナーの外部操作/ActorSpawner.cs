// ============================================================
// 機能: スポナーの生成内容切り替え・削除
// このファイルの役割: 最初に読む。TryDeleteと末尾のSetSpawnPrefab・SetProfile・SetBehaviour。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Spawning/ActorSpawner.cs
// 帰属行: 31 / 233（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

// アクターを出現させるクラスです。

using System.Collections.Generic;
using UnityEngine;

namespace Actor
{
    // スポナーのモードを意味します。時間で出現するか、メソッドで出現するか。
    public enum ActorSpawnMode
    {
        TimedAuto,
        ManualCommand
    }
    
    public class ActorSpawner : MonoBehaviour
    {
        [Header("モード設定")]
        [SerializeField, Tooltip("スポナーのモードを意味します。時間で出現するか、メソッドで出現するか。")] private ActorSpawnMode _spawnMode = ActorSpawnMode.TimedAuto; // スポナーのモードを意味します。時間で出現するか、メソッドで出現するか。
        
        [Header("スポーン設定")]
        [SerializeField, Tooltip("アクターがスポーンする位置です。基本は自分自身を指定します。")] private Transform _spawnPoint;  // アクターがスポーンする位置です。基本は自分自身を指定します。
        [SerializeField, Tooltip("出現させるアクターのプレハブです。")] private ActorRoot _actorPrefab; // 出現させるアクターのプレハブです。
        [SerializeField, Tooltip("出現させるアクターの profile です。")] private ActorProfile _profile;
        [SerializeField, Tooltip("出現させるアクターの behaviour です。")] private ActorBehaviour _behaviour;
        [SerializeField, Min(1), Tooltip("一度に存在できるアクターの数です。")] private int _maxAliveCount = 1; // 一度に存在できるアクターの数
        [SerializeField, Tooltip("これ以上Playerが近づくとアクターがスポーンされない距離です")] private float _noSpawnDistance = 5f;
        
        [Header("リスポーン設定")]
        [SerializeField, Tooltip("ゲーム開始時からスポーンさせるかというフラグです。")] private bool _spawnOnStart = true;   // ゲーム開始時からスポーンさせるかというフラグです。
        [SerializeField, Tooltip("やられたらリスポーンするかという設定です。")] private bool _respawnEnabled = true; // アクターのリスポーン設定です。
        [SerializeField, Tooltip("アクターが消滅してから何秒でリスポーンするかという設定です。")] private float _respawnDelay = 5f;    // アクターが消滅してから何秒でリスポーンするかという設定です。
        
        private readonly List<ActorRoot> _instances = new();
        private bool _waitingRespawn;
        private float _respawnReadyTime;
        
        private Transform _playerTransform;
        private const string PLAYER_TAG = "Player";
        
        ExternalSpawnerIntent _intent;
        
        public int ActiveCount
        {
            get
            {
                RemoveNullInstances();
                return _instances.Count;
            }
        }
        
        public ActorRoot CurrentInstance
        {
            get
            {
                RemoveNullInstances();
                return _instances.Count > 0 ? _instances[0] : null;
            }
        }
        
        public IReadOnlyList<ActorRoot> Instances => _instances;

        // 初期のスポーン処理。最初にスポーンするように言われていればスポーンさせる。
        private void Start()
        {
            _playerTransform = GameObject.FindWithTag(PLAYER_TAG)?.transform;
            switch (_spawnMode)
            {
                case ActorSpawnMode.TimedAuto:
                    if (_spawnOnStart)
                    {
                        TrySpawnOne();

                        // 出現しているアクターが上限よりも少なければ、スポーンさせる準備をする。
                        if (_instances.Count < _maxAliveCount)
                        {
                            PrepareRespawn();
                        }
                        else
                        {
                            _waitingRespawn = false;
                        }
                    }

                    break;
                case ActorSpawnMode.ManualCommand:
                    break;
            }
        }

        // スポーンできるかの判断をしつつ、もしできるならスポーンさせる。
        private void Update()
        {
            switch (_spawnMode)
            {
                case ActorSpawnMode.TimedAuto:
                    if (!_respawnEnabled || !_waitingRespawn) return;
                    if (Time.time < _respawnReadyTime) return;

                    TrySpawnOne();
            
                    // 出現しているアクターが上限よりも少なければ、スポーンさせる準備をする。
                    if (_instances.Count < _maxAliveCount)
                    {
                        PrepareRespawn();
                    }
                    else
                    {
                        _waitingRespawn = false;
                    }

                    break;
                case ActorSpawnMode.ManualCommand:
                    break;
            }
        }

        // 自分が生み出した actor の Lifecycle からデスポーンの知らせを受ける。
        public void NotifyDespawned(ActorRoot instance, ActorEndReason reason)
        {
            
            switch (_spawnMode)
            {
                case ActorSpawnMode.TimedAuto:
                    _instances.Remove(instance);
                    RemoveNullInstances();

                    if (!_respawnEnabled) return;
                    if (_instances.Count >= _maxAliveCount) return;
                    if (_waitingRespawn) return;

                    PrepareRespawn();
                    break;
                case ActorSpawnMode.ManualCommand:
                    _instances.Remove(instance);
                    RemoveNullInstances();
                    break;
            }
        }

        // スポーンさせる具体的な処理。
        private bool TrySpawnOne(ExternalSpawnerIntent  externalIntent = null)
        {
            RemoveNullInstances();
            if (_instances.Count >= _maxAliveCount) return false;

            // スポーンさせる場所を自分の場所に指定
            Transform spawn = _spawnPoint != null ? _spawnPoint : transform;

            // スポーン位置に近い場所にPlayerがいる場合は敵をスポーンしない、
            // のは SpawnMode == TimedAuto の場合のみ
            switch (_spawnMode)
            {
                case ActorSpawnMode.TimedAuto:
                    float sqrDistance = (spawn.position - _playerTransform.position).magnitude;
                    if(sqrDistance <= _noSpawnDistance) return false;
                    break;
            }

            // インスタンスを生成して設定・初期化
            var instance = Instantiate(_actorPrefab, spawn.position, Quaternion.identity);
            instance.Initialize(_profile, _behaviour, this, externalIntent);

            _instances.Add(instance);
            return true;
        }

        // リスポーンの準備をする。
        private void PrepareRespawn()
        {
            _waitingRespawn = true;
            _respawnReadyTime = Time.time + _respawnDelay;
        }

        // 外部からスポーンを呼ぶ用のスクリプト
        public bool RequestSpawn(ExternalSpawnerIntent intent = null)
        {
//------ Land-Eater BEGIN (original lines 177-177) ------
            if (_spawnMode != ActorSpawnMode.ManualCommand) return false;
//------ Land-Eater END ------
            return TrySpawnOne(intent);
        }
        
//------ Land-Eater BEGIN (original lines 181-192) ------
        //外部からスポーンしているActorを殺すスクリプト
        //古い順に1体ずつ削除
        public bool TryDelete()
        {
            if (_spawnMode != ActorSpawnMode.ManualCommand) return false;
            if (_instances.Count <= 0) return false;

            _instances[0].RequestDespawnFromSpawner(this);
            
            return true;
        }

//------ Land-Eater END ------
        // Null インスタンスを掃除する。
        private void RemoveNullInstances()
        {
            _instances.RemoveAll(instance => instance == null);
        }
        
        // シーンビューでのみ実行される描画処理。無視していいよ
        private void OnDrawGizmos()
        {
            // 色を指定（半透明の赤にしておく）
            Gizmos.color = new Color(1, 0, 0, 0.5f);
            // スポナーの位置に球体を表示（サイズは0.5）
            Gizmos.DrawSphere(transform.position, 0.5f);
            // 前方向（+Z）がわかるように線を表示（要りますか？）
            Gizmos.DrawRay(transform.position, transform.forward * 1.0f);
        }
//------ Land-Eater BEGIN (original lines 209-212) ------
        
        //外部からスポーンさせるPrefab,Profile,Behaviourを変更する関数たち
        //Add by LandEater

//------ Land-Eater END ------
        public void SetMaxAliveCount(int count)
        {
            _maxAliveCount = count;
        }

//------ Land-Eater BEGIN (original lines 218-231) ------
        public void SetSpawnPrefab(ActorRoot prefab)
        {
            _actorPrefab =  prefab;
        }

        public void SetProfile(ActorProfile profile)
        {
            _profile = profile;
        }

        public void SetBehaviour(ActorBehaviour behaviour)
        {
            _behaviour = behaviour;
        }
//------ Land-Eater END ------
    }
}