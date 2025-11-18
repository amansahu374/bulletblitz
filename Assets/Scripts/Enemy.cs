using CodeMonkey.HealthSystemCM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject bullet;
    public float speed = 1f;
    public float enemyRadius = 1f;

    private Transform player;
    private Coroutine corot;
    private float coolDownPeriod = 0.5f;

    public void Init(Transform pla, float firingSpeed = 2f)
    {
        player = pla;
        coolDownPeriod = firingSpeed;
        corot = StartCoroutine(ShootBullet());
        GetComponent<HealthSystemComponent>().GetHealthSystem().OnDead += OnDead; ;

    }

    void Update()
    {
        if (player)
        {
            LookTowardsPlayer();

            MoveTowardsPlayer();
        }
    }

    void LookTowardsPlayer()
    {
        Vector3 targetDirection = player.position - transform.position;
        float singleStep = speed * Time.deltaTime;
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDirection, singleStep, 0.0f);
        transform.rotation = Quaternion.LookRotation(newDirection);
    }

    void MoveTowardsPlayer()
    {
        if (Vector3.Distance(transform.position, player.position) > enemyRadius)
        {
            var step = speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, player.position, step);
        }
    }

    IEnumerator ShootBullet()
    {
        while (true)
        {
            yield return new WaitForSeconds(coolDownPeriod);
            var obj = Instantiate(bullet, transform);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localPosition += Vector3.forward * 2;
            obj.transform.localRotation = Quaternion.Euler(90, 0, 0);
            obj.GetComponent<Bullet>().Init();
            obj.transform.SetParent(null);
        }
    }

    public void OnDead(object sender, System.EventArgs e)
    {
        StopCoroutine(corot);
        FindObjectOfType<EnemyGenerator>().EnemyDestroyed();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        GetComponent<HealthSystemComponent>().GetHealthSystem().OnDead -= OnDead; ;
    }
}
