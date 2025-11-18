using CodeMonkey.HealthSystemCM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float bulletSpeed = 0;
    private int damage = 1;
    private Vector3 startPos;

    public void Init(float speed = 15, int d = 1)
    {
        bulletSpeed = speed;
        damage = d;
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * bulletSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, startPos) > 20)
            DestroyBullet();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<HealthSystemComponent>())
        {
            other.GetComponent<HealthSystemComponent>().GetHealthSystem().Damage(damage);
        }
    }

    public void DestroyBullet()
    {
        Destroy(gameObject);
    }
}
