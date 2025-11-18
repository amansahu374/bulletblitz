using CodeMonkey.HealthSystemCM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    public GameObject EnemyPrefab;
    public Transform player;

    public float SpawnTime = 1f;
    public int maxEnemy = 10;
    public int EnemyMaxHealth = 3;

    private float cTime = 0;
    private int enemyCount = 0;
    private GameObject enemyParent;
    private int destroyedEnemy = 0;

    void Start()
    {
        enemyParent = new GameObject();
    }
    

    void Update()
    {
        cTime += Time.deltaTime;

        if(cTime > SpawnTime)
        {
            cTime = 0;

            if(enemyCount < maxEnemy)
            {
                enemyCount++;
                var obj = Instantiate(EnemyPrefab, enemyParent.transform);
                obj.GetComponent<Enemy>().Init(player);
                obj.GetComponent<HealthSystemComponent>().GetHealthSystem().SetHealthMax(Random.Range(1, EnemyMaxHealth), true);
                var pos = GetComponent<GroundGenerator>().GetRandomTile().transform.position;
                pos.y = 1;
                obj.transform.position = pos;
            }
        }
    }

    public void EnemyDestroyed()
    {
        enemyCount--;
        destroyedEnemy++;

        if(destroyedEnemy > 10)
        {
            EnemyMaxHealth = 4;
            maxEnemy = 15;
            SpawnTime = 4;
        }

        if(destroyedEnemy > 20)
        {
            EnemyMaxHealth = 5;
            maxEnemy = 18;
            SpawnTime = 3;
        }

        if(destroyedEnemy > 30)
        {
            maxEnemy = 20;
            SpawnTime = 2.5f;
        }
    }
}
