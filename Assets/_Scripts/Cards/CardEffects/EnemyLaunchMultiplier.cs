using UnityEngine;
using System;

[CreateAssetMenu(fileName = "EnemyLaunchMultiplier", menuName = "Scriptable Objects/Cards/Card Effects/EnemyLaunchMultiplier")]
public class EnemyLaunchMultiplier : CardEffect
{
    public static event Action OnMultiplyEnemyLaunch; 

    public override void ApplyEffect()
    {
        Debug.Log("EnemyLaunchMultiplier card effect applied.");
        OnMultiplyEnemyLaunch?.Invoke(); 
    }
}
