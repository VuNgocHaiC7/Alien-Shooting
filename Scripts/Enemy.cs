using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed;
    public GameObject deadVfxPrefab;

    private bool _canSlow;
    private bool _isDead;

    public bool CanSlow { get => _canSlow; set => _canSlow = value; }
    public bool IsDead { get => _isDead; set => _isDead = value; }

    private void Update()
    {
        if (Time.timeScale >= 1)
        {
            transform.Translate(Vector3.down * Time.deltaTime * moveSpeed, Space.World); // Normal speed
        }
        else
        {
            transform.Translate(Vector3.down * Time.deltaTime, Space.World); // Slowed speed
        }
    }

    public void Dead()
    {
        if(_isDead)
            return;

        _isDead = true;
        Instantiate(deadVfxPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
        if (GameManager.Ins)
        {
            GameManager.Ins.Killed++;
            GameManager.Ins.AddScore();
        }
    }
}
