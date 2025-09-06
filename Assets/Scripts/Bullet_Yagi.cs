using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_Yagi : BulletBase
{
    Vector3 _velocity;
    Collider[] _colliders;
    Vector3 _startPos;
    float _range = 400f;
    float _knockback = 1000f;

    private void Start()
    {
        _startPos = this.transform.position;
        this.gameObject.GetComponent<MeshRenderer>().material.color = Color.red;
    }

    public override void Bang()
    {
        _velocity = Logic.GetRandomTargetVec(this);
        _colliders = Physics.OverlapSphere(this.transform.position, _range);
        foreach (var collider in _colliders)
        {
            if (collider.name != "Bullet_Yagi" && collider.name != "YagiKotaro")
            {
                for (int i = 0; i < 11; i++)
                {
                    Logic.DamageToTarget(this.gameObject, collider.gameObject);
                }
                collider.gameObject.transform.position += Vector3.up * _knockback; //　弾が当たったら上に飛ばす
            }
        }
    }

    private void Update()
    {
        Vector3 before = this.transform.position;
        this.transform.position = _startPos;
        Vector3 after = this.transform.position;
    }

    private void LateUpdate()
    {
        this.transform.position = _startPos;
    }

    void OnCollisionEnter(Collision collision)
    {
        //　一発当たれば即死
        for (int i = 0; i < 11; i++)
        {
            Logic.DamageToTarget(this.gameObject, collision.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, 50);
    }
}
