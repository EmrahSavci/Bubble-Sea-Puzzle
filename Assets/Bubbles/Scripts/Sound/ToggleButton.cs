using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/*
  28.02.2020 - first
  18.02.2021 - SetOnWithoutNotify
 */

namespace Mkey
{
    public class ToggleButton : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField]
        private Sprite onSprite;
        [SerializeField]
        private Sprite offSprite;
        [SerializeField]
        private Image IconImage;
        [SerializeField]
        private Sprite onIconSprite;
        [SerializeField]
        private Sprite offIconSprite;
        [SerializeField]
        private string key;
        public Button.ButtonClickedEvent clickEvent;

        public bool IsOn { get { return isOn; } set { isOn = value; Refresh(); } }
        #region temp vars
        private bool isOn;
        Image image;
        #endregion temp vars

        #region regular

        #endregion regular

        void Start()
        {
            if(PlayerPrefs.GetInt(key, 1) == 1)
            {
                isOn = true;
            }
            else
            {
                isOn = false;
            }
            Refresh();
        }
        private void Refresh()
        {
            if (image == null) image = GetComponent<Image>();
            if (image) image.sprite = isOn ? onSprite : offSprite;
            if (IconImage != null) IconImage.sprite = isOn ? onIconSprite : offIconSprite;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsOn = !IsOn;
            PlayerPrefs.SetInt(key, IsOn ? 0 : 1);
            if(key == GameData.Instance.MusicKey)
            {
                SoundManager.Instance.onChangeMusicAudio?.Invoke();
            }
            else if (key == GameData.Instance.SoundKey)
            {
                SoundManager.Instance.onChangeSoundAudio?.Invoke();
            }
            clickEvent?.Invoke();
        }

        public void SetOnWithoutNotify(bool on)
        {
            isOn = on; 
            Refresh();
        }
    }
}
