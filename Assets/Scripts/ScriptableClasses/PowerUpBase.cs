using UnityEngine;

[CreateAssetMenu(fileName = "powerUp", menuName = "ScriptableObjects/CreatePowerUp", order = 1)]
public class PowerUpBase : ScriptableObject
{
    public int damage;
    public float radius;
    public float timeToDetonate;
    public Sprite image;
    public GameObject model;
}