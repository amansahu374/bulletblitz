using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosive : MonoBehaviour
{
    public ParticleSystem[] effect; 

    private float timeToExplode = 2;
    private float scale = 5;

    // Start is called before the first frame update
    public void Init(float s)
    {
        scale = s;
        foreach (var item in effect)
        {
            var ss = item.main.startSize;
            ss.constant = s + 2;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.localScale.x <= scale)
        {
            var speed = scale / timeToExplode;
            transform.localScale += Vector3.one * speed * Time.deltaTime;
        }
        else
        {
            OnComplete();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            other.GetComponent<Bullet>().DestroyBullet();
        }
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy>().OnDead(null, null);
        }
    }

    void OnComplete()
    {
        Destroy(gameObject);
    }
}
