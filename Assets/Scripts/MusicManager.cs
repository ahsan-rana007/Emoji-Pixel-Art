
using UnityEngine;

public class MusicManager : MonoBehaviour
{

    public static MusicManager controller;

    public AudioSource backgroundSource;
    public AudioSource clickSource;
    public AudioSource colorSource;
    public AudioSource colorButtonSource;


    public AudioClip success;
    public AudioClip completion;
    public AudioClip[] bgSounds;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        controller = this;
        music((PlayerPrefs.GetInt("IsMusicOn", 1) == 0) ? true : false);
        sound((PlayerPrefs.GetInt("IsSoundOn", 1) == 0) ? true : false);
        int p = PlayerPrefs.GetInt("MusicCollection", 0);
        changeMusic(p);
    }

    public void music(bool value)
    {
        backgroundSource.mute = value;
    }

    public void sound(bool value)
    {
        clickSource.mute = value;
        colorSource.mute = value;
        colorButtonSource.mute = value;
    }

    public void changeMusic(int i)
    {
        backgroundSource.clip = bgSounds[i];
        backgroundSource.Play();

    }
    public void click()
    {
        clickSource.Play();
    }

    public void colorVoxelSound()
    {
        colorSource.Play();
    }
    public void colorButtonSound()
    {
        colorButtonSource.Play();
    }

    public void completionSound()
    {
        if (colorSource.clip != completion)
            colorSource.clip = completion;
        colorSource.Play();
    }
    public void successSound()
    {
        colorSource.clip = success;
        colorSource.Play();
    }

}
