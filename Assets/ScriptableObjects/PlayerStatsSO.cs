using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "Scriptable Objects/PlayerStatsSO")]
public class PlayerStatsSO : ScriptableObject
{
    public int maxHealth = 100;
    public float attackPower = 5;
    public float defense = 1;
    public float speed = 5f;
}