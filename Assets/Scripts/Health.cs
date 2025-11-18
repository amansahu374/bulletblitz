using UnityEngine;

public class Health : MonoBehaviour
{
    public int health = 3;

    public void Init(int v)
    {
        health = v;
    }

    public int GiveDamage(int damage)
    {
        health -= damage;

        return health;
    }
}
