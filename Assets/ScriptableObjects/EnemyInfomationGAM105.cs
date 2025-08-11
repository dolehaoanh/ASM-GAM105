using UnityEngine;

[CreateAssetMenu(fileName = "EnemyInfomationGAM105", menuName = "Scriptable Objects/EnemyInfomationGAM105")] //cach viet ten
//thuoc tinh - class o dau class (o trong 2 ngoac vuong [])
public class EnemyInfomationGAM105 : ScriptableObject
{
    public float health;
    public float maxHealth;
    public float speed;
    public int atkDmg;
    public float def;

    public float atkRange;
    public float atkCd = 5f;
}
