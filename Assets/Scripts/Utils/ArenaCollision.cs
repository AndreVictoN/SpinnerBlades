using System.Collections.Generic;
using UnityEngine;

public class ArenaCollision : MonoBehaviour
{
    private List<Vector2> points = new List<Vector2>();
    private EdgeCollider2D edgeCollider;
    private SpriteRenderer spr;

    void Awake()
    {
        edgeCollider = GetComponent<EdgeCollider2D>();
        spr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        float radius = 0.5f;

        for (int i = 0; i < 360; i += 10)
        {
            float rad = i * Mathf.Deg2Rad;

            points.Add(new Vector2(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius));
        }

        points.Add(points[0]);
        edgeCollider.points = points.ToArray();
    }
}
