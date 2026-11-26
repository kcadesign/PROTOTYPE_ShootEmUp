using UnityEngine;
using UnityEngine.Events;
using System;

public class HandleDeath : MonoBehaviour
{
    public UnityEvent OnDeath;
    public UnityEvent OnCollateralDamage;
    public static event Action OnEnemyDeath;
    public static event Action OnBossDeath;
    //private bool _isDead = false;
    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        if(_health.GetHealth() <= 0 /*&& !_isDead*/)
        {
            //_isDead = true;
            OnDeath?.Invoke();
            //SignalDeath();
            //Debug.Log(gameObject.name + " has been disabled.");
            gameObject.SetActive(false);
        }
    }

    //public bool GetAlive()
    //{
    //    return _health.GetHealth() > 0;
    //}

    public void InstantiatePrefab(GameObject prefab)
    {
        Camera camera = Camera.main;
        Vector3 spawnPosition =
            transform.position - camera.transform.forward * 15f;

        // instantiate a prefab outside of its parent heirarchy
        Instantiate(prefab, spawnPosition, Quaternion.identity, null);
    }

    public void SignalDeath()
    {
        OnEnemyDeath?.Invoke();
    }

    public void SignalBossDeath()
    {
        OnBossDeath?.Invoke();
    }

    public void CollateralDamage()
    {
        Debug.Log("Collateral damage received by " + gameObject.name);
        //_isDead = true;
        OnCollateralDamage?.Invoke();
        gameObject.SetActive(false);
    }
}
