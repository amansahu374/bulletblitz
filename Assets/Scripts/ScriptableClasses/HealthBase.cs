using UnityEngine;

[CreateAssetMenu(fileName = "health", menuName = "ScriptableObjects/CreateHealthPotion", order = 1)]
public class HealthBase : ScriptableObject
{
    [Range(0, 10)] public int health;
    public Sprite image;
    public GameObject model;
}