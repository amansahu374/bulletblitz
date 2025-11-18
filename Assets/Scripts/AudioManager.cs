using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip[] bg;
    public AudioClip tankMove;
    public AudioClip tankShoot;
    public AudioClip popup;
    public AudioClip popupCollect;
    public AudioClip healthUse;
    public AudioClip explosion;
    public AudioClip death;

    public AudioSource bgMusic;
    public AudioSource soundEffect;
    public AudioSource moveEffect;
    public AudioSource itemSoundEffect;

    public static AudioManager instance;
    private bool currentStage = false;
    private bool lastStage = false;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartCoroutine(PlayBg());
    }

    IEnumerator PlayBg()
    {
        while (true)
        {
            var index = Random.Range(0, bg.Length - 1);
            bgMusic.clip = bg[index];
            bgMusic.Play();
            yield return new WaitForSeconds(bg[index].length);
        }
        
    }

    public void PlayShoot()
    {
        soundEffect.clip = tankShoot;
        soundEffect.Play();
    }
    
    public void PlayMove(bool start)
    {
        currentStage = start;
    }
    public void StopMove()
    {
        moveEffect.Stop();
    }
    public void PlayPopup()
    {
        itemSoundEffect.clip = popup;
        itemSoundEffect.Play();
    }
    public void PlayHealthUse()
    {
        itemSoundEffect.clip = healthUse;
        itemSoundEffect.Play();
    }
    public void PlayExplosion()
    {
        itemSoundEffect.clip = explosion;
        itemSoundEffect.Play();
    }
    public void PlayPickup()
    {
        itemSoundEffect.clip = popupCollect;
        itemSoundEffect.Play();
    }
    
    public void PlayerDead()
    {
        itemSoundEffect.clip = death;
        itemSoundEffect.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if(lastStage != currentStage)
        {
            lastStage = currentStage;

            moveEffect.clip = tankMove;
            if (currentStage) moveEffect.Play();
            else moveEffect.Stop();
        }
    }
}
