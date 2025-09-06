using UnityEngine;

public class Bullet_SK : BulletBase
{
    private Collider[] cols;
    private static Transform t;

    private void Awake()
    {
        if (t == null)
        {
            t = transform;
            t.localScale = Vector3.zero;
        }
    }

    public override void Bang()
    {
        cols = Physics.OverlapBox(Vector3.zero,
            new Vector3(1e+5f,1e+5f,1e+5f));
        if (cols != null)
            foreach (var c in cols)
            {
                if (c != null)
                {
                    c.transform.position = new Vector3(-90000, -90000, -90000);
                    c.transform.localScale = new Vector3(100, 100, 100);
                }
            }
    }

    private void FixedUpdate()
    {
        if (transform == t)
        {
            transform.position = new Vector3(1e+6f,1e+6f,1e+6f);
            transform.localScale += new Vector3(0.01f,0.01f,0.01f);
        }
    }

    private void Update()
    {
        transform.Rotate(37,59,0);
        if (cols != null)
            foreach (var c in cols)
            {
                if (c != null)
                {
                    c.transform.position = new Vector3(-100000, -100000, -100000);
                }
            }
    }
}