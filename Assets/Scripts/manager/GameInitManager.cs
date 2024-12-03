using UnityEngine;

namespace Manager
{
    public class GameInitManager: MonoBehaviour
    {
        private void Start()
        {
            var soundManager = GetComponent<SoundManager>();
            SoundManager.Instance.PlayBackgroundMusic(soundManager.defaultBackgroundMusic);
        }

        private void OnDestroy()
        {
            SoundManager.Instance.StopBackgroundMusic();
        }
    }
}