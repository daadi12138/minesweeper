using UnityEngine;

namespace Manager
{
    public class GameInitManager: MonoBehaviour
    {
        public AudioClip backgroundMusicClip;
        private void Start()
        {
            SoundManager.Instance.PlayBackgroundMusic(backgroundMusicClip);
        }

        private void OnDestroy()
        {
            SoundManager.Instance.StopBackgroundMusic();
        }
    }
}