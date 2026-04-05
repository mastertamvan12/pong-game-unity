using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PongBall : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float speedIncrease = 0.5f;
    [SerializeField] float startSpeed = 5f;
    [SerializeField] float maxSpeed = 12f;
    float currentSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = startSpeed;
    }

    void OnEnable()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }

    Vector2 GenerateRandomDirection()
    {
        float x = UnityEngine.Random.value > 0.5f ? 1f : -1f;

        float y = UnityEngine.Random.Range(-0.8f, 0.8f);

        if (Mathf.Abs(y) < 0.3f)
        {
            y = 0.3f * Mathf.Sign(y == 0 ? 1 : y);
        }

        return new Vector2(x, y).normalized;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        currentSpeed += speedIncrease;
        currentSpeed = Mathf.Clamp(currentSpeed, startSpeed, maxSpeed);
        rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;
    }

    public void LaunchBall()
    {
        currentSpeed = startSpeed;
        rb.linearVelocity = GenerateRandomDirection() * currentSpeed;
    }
}
