using UnityEngine;

[CreateAssetMenu(fileName = "weapon", menuName = "ScriptableObjects/CreateWeapon", order = 1)]
public class WeaponBase: ScriptableObject
{
    public string weaponName;
    [Range(0, 10)] public float bulletPerSecond;
    [Range(0, 5)] public int weaponDamage;
    [Range(0, 50)] public int magazineSize;
    public Sprite image;
    public GameObject model;
}