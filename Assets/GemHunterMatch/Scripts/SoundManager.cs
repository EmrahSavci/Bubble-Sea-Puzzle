using Match3;
using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource SoundAudioSource;
    public AudioSource BackgroundMusicAudioSource;
    public AudioSource GameMusicAudioSource;


    public int SoundValue = 1;
    public int MusicValue = 1;

    public Action onChangeMusicAudio;
    public Action onChangeSoundAudio;
    private void OnEnable()
    {
        onChangeMusicAudio += ChangeMusicValue;
        onChangeSoundAudio += ChangeSoundValue;
    }
    void OnDisable()
    {
        onChangeMusicAudio -= ChangeMusicValue;
        onChangeSoundAudio -= ChangeSoundValue;
    }
    void Start()
    {
       if(MusicValue==1)
        {
         GameManager.Instance.SwitchMusic(GameManager.Instance.Settings.SoundSettings.MenuSound);
            GameMusicAudioSource.Play();
        }
            
    }
    public void ChangeSoundValue()//ses değerini değiştirmek için kullanılır
    {
        if(PlayerPrefs.GetInt(GameData.Instance.SoundKey) == 1)
        {
            PlayerPrefs.SetInt(GameData.Instance.SoundKey, 0);
            SoundValue = 0;
            SoundAudioSource.mute = true;
        }
        else
        {
            PlayerPrefs.SetInt(GameData.Instance.SoundKey, 1);
            SoundValue = 1;
            SoundAudioSource.mute = false;
        }
    }
    public void ChangeMusicValue()//müzik değerini değiştirmek için kullanılır
    {
        if (PlayerPrefs.GetInt(GameData.Instance.MusicKey) == 1)
        {
            PlayerPrefs.SetInt(GameData.Instance.MusicKey, 0);
            MusicValue = 0;
          //  BackgroundMusicAudioSource.mute=true;
            GameMusicAudioSource.mute = true;
            
        }
        else
        {
            PlayerPrefs.SetInt(GameData.Instance.MusicKey, 1);
            MusicValue = 1;
            //BackgroundMusicAudioSource.mute = false;
            GameMusicAudioSource.mute = false;
            GameMusicAudioSource.Play();
        }
    }
    public void PlayButtonClickSound()//butona tıklandığında çıkan sesi çalar
    {
        SoundAudioSource.PlayOneShot(GameManager.Instance.Settings.SoundSettings.ButtonClickSound);
    }
    public void PlayPopUpOpen()//popup açıldığında çıkan sesi çalar
    {
        SoundAudioSource.PlayOneShot(GameManager.Instance.Settings.SoundSettings.PopUpOpen);
    }
    public void PlayPopUp()//Popuplar içerisindeki butonlara tıklandığında çıkan sesi çalar
    {
        SoundAudioSource.PlayOneShot(GameManager.Instance.Settings.SoundSettings.PopUpClick);
    }
    void Awake()
    {
        Instance = this;
        SoundValue = PlayerPrefs.GetInt(GameData.Instance.SoundKey, 1);
        MusicValue = PlayerPrefs.GetInt(GameData.Instance.MusicKey, 1);
        
    }
}
