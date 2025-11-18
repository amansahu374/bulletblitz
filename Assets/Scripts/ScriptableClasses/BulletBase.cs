using UnityEngine;

[CreateAssetMenu(fileName = "bullet", menuName = "ScriptableObjects/CreateBullet", order = 1)]
public class BulletBase : ScriptableObject
{
    [Range(0, 20)] public int count;
    public Sprite image;
    public GameObject model;
}