using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 課題用の弾処理
/// NOTE: 唯一編集するコード
/// </summary>
//HiyoshiDesu日吉です
public class Bullet_TH : BulletBase
{
    Vector3 _velocity;
    Vector3 _initialPosition;
    public override void Bang()
    {
        _velocity = Logic.GetRandomTargetVec(this);
        _initialPosition = this.transform.position;
    }

    private void Update()
    {
        Vector3 before = this.transform.position;
        this.transform.position += _velocity*19.9f;
        Vector3 after = this.transform.position;
        
        
        Vector3 scale = Vector3.one * (1 +((_initialPosition - after).magnitude) * 0.1f);
        this.transform.localScale = scale + new Vector3(0.1f, 0.1f, 0.1f);

        //テスト用に距離を出す
        //Debug.Log((after - before).magnitude);
    }

    void OnCollisionEnter(Collision collision)
    {
        Logic.DamageToTarget(this.gameObject, collision.gameObject);
    }
}
