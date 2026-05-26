using UnityEngine;

/*
  20.09.2020 - first
 */
namespace Mkey
{
    public class PlaySound : MonoBehaviour
    {
        [SerializeField]
        private AudioClip clip;
        [SerializeField]
        private float delay;

        

       public void PlayClip()
        {
          //SoundManager.Instance.PlaySound(clip, delay);
        }
    }
}
