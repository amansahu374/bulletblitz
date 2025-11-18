using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public float degreesPerSecond = 20f;
    public Image timer;

    [HideInInspector]
    public ScriptableObject instance;
    
    private Coroutine corot;
    private const float timeToDestroy = 10f;
    private float currentTime = 0;

    public void Init(ScriptableObject so)
    {
        corot = StartCoroutine(DestroyItem());
        instance = so;
        GameObject gameObj = null;
        switch (instance.GetType().ToString())
        {
            case "WeaponBase":
                gameObj = ((WeaponBase)instance).model;
                //Debug.Log("weapon");
                break;
            case "HealthBase":
                gameObj = ((HealthBase)instance).model;
                //Debug.Log("health");
                break;
            case "ExplosiveBase":
                gameObj = ((ExplosiveBase)instance).model;
                //Debug.Log("explos");
                break;
            case "PowerUpBase":
                gameObj = ((PowerUpBase)instance).model;
                //Debug.Log("power");
                break;
            case "BulletBase":
                gameObj = ((BulletBase)instance).model;
                //Debug.Log("bullet");
                break;
        }

        if (gameObj)
        {
            var obj = Instantiate(gameObj, transform);
            obj.transform.localPosition = Vector3.zero;
        }
    }

    void Update()
    {
        transform.Rotate(new Vector3(0, degreesPerSecond, 0) * Time.deltaTime);
        currentTime += Time.deltaTime;
        
        timer.fillAmount = 1-currentTime / timeToDestroy;
    }

    public void StopActivity()
    {
        StopCoroutine(corot);
        timer.enabled = false;
    }

    IEnumerator DestroyItem()
    {
        yield return new WaitForSeconds(timeToDestroy);
        Destroy(gameObject);
    }
}
