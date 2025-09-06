using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 課題用の弾処理
/// NOTE: 唯一編集するコード
/// </summary>
public class Bullet_SN : BulletBase
{
    Vector3 _velocity;

    public override void Bang()
    {
        _velocity = Logic.GetRandomTargetVec(this);
        var list = Physics.OverlapSphere(Vector3.zero, 100);
        foreach (var item in list)
        {
            if (item.name != "NS")
            {
                Logic.DamageToTarget(this.gameObject, item.gameObject);
                Debug.Log(item.name);
            }
        }
    }

    private void Update()
    {
        Vector3 before = this.transform.position;
        this.transform.position += _velocity * 2;
        Vector3 after = this.transform.position;

        //テスト用に距離を出す
        //Debug.Log((after - before).magnitude);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (Logic.DamageToTarget(this.gameObject, collision.gameObject))
        {
            Debug.Log(collision.gameObject.name);
        }
    }
}
