using UnityEngine;

[CreateAssetMenu(fileName = "explosive", menuName = "ScriptableObjects/CreateExplosive", order = 1)]
public class ExplosiveBase : ScriptableObject
{
    [Range(5, 10)] public int damage;
    [Range(2, 10)] public float radius;
    public Sprite image;
    public GameObject model;
}