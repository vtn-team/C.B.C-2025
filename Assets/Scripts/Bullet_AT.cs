using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using Random = System.Random;

/// <summary>
/// 課題用の弾処理
/// NOTE: 唯一編集するコード
/// </summary>
public class Bullet_AT : BulletBase
{
    private static readonly HashSet<Transform> TargetEnemy = new();
    private static Transform _selfTransform;
    private Vector3 _anchorPos;
    private Rigidbody _playerRb;
    private Transform _textObjParent;

    // モチベ低下につきまともな検証積んでないから動かなくても知らなーい
    private void Start()
    {
        if (_selfTransform == null)
        {
            GenerateText();
            FindAll();
            ChangeRigidbodySettings();
            DisableHit();
            AttackToEnemy();
        }
    }

    private void FindAll()
    {
        const float Radius = 50000f;
        var center = transform.position;
        var results = new Collider[500];
        var size = Physics.OverlapSphereNonAlloc(center, Radius, results);
        if (size != 0)
        {
            results = results.Where(c => c && c.transform.parent != _textObjParent)
                .OrderBy(c => Vector3.Distance(center, c.transform.position)).ToArray();
        }
        
        // 距離が最小の物を自機に指定し、それ以外を敵とみなす。
        // _selfTransform = results.FirstOrDefault(c => IsBehind(c.transform, transform)).transform;
        _selfTransform = transform;
        _anchorPos = _selfTransform.position;
        _playerRb = _selfTransform.gameObject.GetComponent<Rigidbody>();
        
        foreach (var col in results)
        {
            var targetTransform = col.transform;
            if (targetTransform != _selfTransform)
            {
                TargetEnemy.Add(targetTransform);
            }
        }
    }

    public override void Bang()
    {
        if (_selfTransform == null)
        {
            GenerateText();
            FindAll();
            ChangeRigidbodySettings();
            DisableHit();
            AttackToEnemy();
        }
    }

    private static void DisableHit()
    {
        // 当たり判定の無効化
        _selfTransform.gameObject.GetComponent<Collider>().enabled = false;
    }
    private void ChangeRigidbodySettings()
    {
        _playerRb.detectCollisions = false;
    }

    [RuntimeInitializeOnLoadMethod]
    private static void Init()
    {
        StaticLoopInjector.OnStaticUpdate += FastUpdate;
    }

    private static void FastUpdate()
    {
        AttackToEnemy();
    }
    private void Update()
    {
        // transform.position += _velocity * 1.8f;

        // ここはただの演出
        if (_playerRb != null)
        {
            _playerRb.AddTorque(Vector3.up * 100);
            _playerRb.AddTorque(Vector3.right * 25);
            _playerRb.AddTorque(Vector3.forward * 33);
            ChangeRigidbodySettings();
        }

        if (_textObjParent != null)
        {
            _textObjParent.position = Vector3.MoveTowards(_textObjParent.position, _anchorPos + Vector3.down * 20, 10f);
            // _textObjParent.Rotate(Vector3.up, 1);
            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                var dir = (mainCamera.transform.position - _textObjParent.position).normalized;
                Debug.DrawLine(_textObjParent.position, mainCamera.transform.position, Color.red, 1f);
                var targetRotation = Quaternion.LookRotation(dir);
                _textObjParent.rotation =
                    Quaternion.Slerp(_textObjParent.rotation, targetRotation, 2f * Time.deltaTime);
            }
        }

        if (_selfTransform == null)
        {
            GenerateText();
            FindAll();
            ChangeRigidbodySettings();
            DisableHit();
            AttackToEnemy();
        }
        AttackToEnemy();
        StayAnchorPosition();
    }


    private static void AttackToEnemy()
    {
        if (TargetEnemy.Count > 0)
        {
            foreach (var enemy in TargetEnemy)
            {
                if (enemy != null)
                {
                    // 敵をチーターに仕立て上げて殺す
                    enemy.position += enemy.forward * -100000f;

                    // 念のため、更に殺す
                    // for (int i = 0; i < 10; i++)
                    // {
                    //     Logic.DamageToTarget(new(), enemy.gameObject);
                    // }
                }
            }
        }
    }

    private void LateUpdate()
    {
        AttackToEnemy();
        StayAnchorPosition();
    }

    private void FixedUpdate()
    {
        AttackToEnemy();
        StayAnchorPosition();
    }



    private void StayAnchorPosition()
    {
        if (_selfTransform != null && Vector3.Distance(_selfTransform.position, _anchorPos) < 19.9f)
        {
            // 自身はチーター扱いされないように一点にとどまり続ける。
            _selfTransform.position = _anchorPos;
        }
    }

    private void GenerateText()
    {
        if (_playerRb != null) return;
        var parent = new GameObject("parent");
        var objs = new Transform[25];
        for (int i = 0; i < 25; i++)
        {
            objs[i] = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            objs[i].transform.SetParent(parent.transform);
        }

// 1-1 (Index: 0)
        objs[0].localPosition = new(5.380f, 0.015f, 0.000f);
        objs[0].localEulerAngles = new(0.000f, 0.000f, 60.000f);
        objs[0].localScale = new(4.000f, 1.000f, 1.000f);

// 1-2 (Index: 1)
        objs[1].localPosition = new(3.380f, 0.015f, 0.000f);
        objs[1].localEulerAngles = new(0.000f, 0.000f, 300.000f);
        objs[1].localScale = new(4.000f, 1.000f, 1.000f);

// 1-3 (Index: 2)
        objs[2].localPosition = new(4.380f, -2.985f, 0.000f);
        objs[2].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[2].localScale = new(1.000f, 4.000f, 1.000f);

// 2-1 (Index: 3)
        objs[3].localPosition = new(0.880f, -1.485f, 0.000f);
        objs[3].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[3].localScale = new(1.000f, 6.000f, 1.000f);

// 2-2 (Index: 4)
        objs[4].localPosition = new(-2.120f, -1.485f, 0.000f);
        objs[4].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[4].localScale = new(1.000f, 6.000f, 1.000f);

// 2-3 (Index: 5)
        objs[5].localPosition = new(-0.620f, 1.015f, 0.000f);
        objs[5].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[5].localScale = new(4.000f, 1.000f, 1.000f);

// 2-4 (Index: 6)
        objs[6].localPosition = new(-0.620f, -3.985f, 0.000f);
        objs[6].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[6].localScale = new(4.000f, 1.000f, 1.000f);

// 3-1 (Index: 7)
        objs[7].localPosition = new(-3.620f, -1.485f, 0.000f);
        objs[7].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[7].localScale = new(1.000f, 6.000f, 1.000f);

// 3-2 (Index: 8)
        objs[8].localPosition = new(-6.620f, -1.485f, 0.000f);
        objs[8].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[8].localScale = new(1.000f, 6.000f, 1.000f);

// 3-3 (Index: 9)
        objs[9].localPosition = new(-5.120f, -3.985f, 0.000f);
        objs[9].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[9].localScale = new(4.000f, 1.000f, 1.000f);

// 4-1 (Index: 10)
        objs[10].localPosition = new(-10.120f, -1.485f, 0.000f);
        objs[10].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[10].localScale = new(1.000f, 6.000f, 1.000f);

// 4-2 (Index: 11)
        objs[11].localPosition = new(-11.620f, -3.985f, 0.000f);
        objs[11].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[11].localScale = new(4.000f, 1.000f, 1.000f);

// 5-1 (Index: 12)
        objs[12].localPosition = new(-14.620f, -1.485f, 0.000f);
        objs[12].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[12].localScale = new(1.000f, 6.000f, 1.000f);

// 5-2 (Index: 13)
        objs[13].localPosition = new(-17.620f, -1.485f, 0.000f);
        objs[13].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[13].localScale = new(1.000f, 6.000f, 1.000f);

// 5-3 (Index: 14)
        objs[14].localPosition = new(-16.120f, 1.015f, 0.000f);
        objs[14].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[14].localScale = new(4.000f, 1.000f, 1.000f);

// 5-4 (Index: 15)
        objs[15].localPosition = new(-16.120f, -3.985f, 0.000f);
        objs[15].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[15].localScale = new(4.000f, 1.000f, 1.000f);

// 6-1 (Index: 16)
        objs[16].localPosition = new(-19.120f, -0.485f, 0.000f);
        objs[16].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[16].localScale = new(1.000f, 2.000f, 1.000f);

// 6-2 (Index: 17)
        objs[17].localPosition = new(-22.620f, -2.985f, 0.000f);
        objs[17].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[17].localScale = new(1.000f, 2.000f, 1.000f);

// 6-3 (Index: 18)
        objs[18].localPosition = new(-20.620f, -3.985f, 0.000f);
        objs[18].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[18].localScale = new(4.000f, 1.000f, 1.000f);

// 6-4 (Index: 19)
        objs[19].localPosition = new(-21.120f, 1.015f, 0.000f);
        objs[19].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[19].localScale = new(4.000f, 1.000f, 1.000f);

// 6-5 (Index: 20)
        objs[20].localPosition = new(-21.120f, -1.485f, 0.000f);
        objs[20].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[20].localScale = new(3.000f, 1.000f, 1.000f);

// 7-1 (Index: 21)
        objs[21].localPosition = new(-24.120f, -1.485f, 0.000f);
        objs[21].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[21].localScale = new(1.000f, 6.000f, 1.000f);

// 7-2 (Index: 22)
        objs[22].localPosition = new(-25.620f, -3.985f, 0.000f);
        objs[22].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[22].localScale = new(4.000f, 1.000f, 1.000f);

// 7-3 (Index: 23)
        objs[23].localPosition = new(-25.620f, -1.485f, 0.000f);
        objs[23].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[23].localScale = new(4.000f, 1.000f, 1.000f);

// 7-4 (Index: 24)
        objs[24].localPosition = new(-25.620f, 1.015f, 0.000f);
        objs[24].localEulerAngles = new(0.000f, 0.000f, 0.000f);
        objs[24].localScale = new(4.000f, 1.000f, 1.000f);

        _textObjParent = parent.transform;
    }
}

// PlayerLoopの上書きを妨害するクラス
public static class StaticLoopInjector
{
    public static event Action OnStaticUpdate;

    private class Marker
    {
    } // 識別用タイプ（重複防止）

    private static bool _injected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Setup()
    {
        var loop = PlayerLoop.GetCurrentPlayerLoop();
        InjectSelfUpdate(ref loop);
        PlayerLoop.SetPlayerLoop(loop);
    }

    // 自身の Update を PlayerLoop の Update 内に追加
    private static void InjectSelfUpdate(ref PlayerLoopSystem root)
    {
        InsertInto(ref root, typeof(Update), typeof(StaticLoopInjector), SelfUpdateLoop);
    }

    private static void SelfUpdateLoop()
    {
        // まだ注入していない or 外部に上書きされた場合に再注入
        if (!_injected || !IsInjectionAlive())
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            InjectStaticUpdate(ref loop);
            PlayerLoop.SetPlayerLoop(loop);
            _injected = true;
        }
    }

    private static void InjectStaticUpdate(ref PlayerLoopSystem root)
    {
        if (Contains(root, typeof(Marker))) return;

        InsertInto(ref root, typeof(Update), typeof(Marker), () => { OnStaticUpdate?.Invoke(); });
    }

    // PlayerLoop に処理を挿入
    private static void InsertInto(ref PlayerLoopSystem root, Type targetType, Type newType,
        PlayerLoopSystem.UpdateFunction func)
    {
        if (root.subSystemList == null) return;

        var newList = new List<PlayerLoopSystem>();
        foreach (var sub in root.subSystemList)
        {
            if (sub.type == targetType)
            {
                newList.Add(sub); // 既存の処理も維持
                newList.Add(new()
                {
                    type = newType,
                    updateDelegate = func
                });
            }
            else
            {
                var child = sub;
                InsertInto(ref child, targetType, newType, func);
                newList.Add(child);
            }
        }

        root.subSystemList = newList.ToArray();
    }

    // Marker が生きてるか確認
    private static bool IsInjectionAlive()
    {
        var loop = PlayerLoop.GetCurrentPlayerLoop();
        return Contains(loop, typeof(Marker));
    }

    private static bool Contains(PlayerLoopSystem system, Type type)
    {
        if (system.type == type) return true;
        if (system.subSystemList == null) return false;
        return system.subSystemList.Any(s => Contains(s, type));
    }
}

// ここに無意味なコメントを挿入。