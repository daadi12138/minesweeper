using System;
using System.Collections.Generic;
using UnityEngine;

namespace Manager
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance;

        [Serializable]
        public class SoundGroup
        {
            public string groupName; // 组名
            public List<AudioClip> audioClips; // 音效列表
        }

        [Header("音效分组")] public List<SoundGroup> soundGroups;

        [Header("背景音乐设置")] public AudioSource backgroundMusicSource; // 背景音乐音源
        public AudioClip defaultBackgroundMusic; // 默认背景音乐

        private Dictionary<string, AudioSource> audioSources; // 存储音源
        private Dictionary<string, AudioClip> soundLibrary; // 存储所有音效

        [Header("音量设置")] [Range(0f, 1f)] public float masterVolume = 1.0f;
        [Range(0f, 1f)] public float musicVolume = 0.5f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Initialize()
        {
            audioSources = new Dictionary<string, AudioSource>();
            soundLibrary = new Dictionary<string, AudioClip>();

            // 遍历所有分组，加载音效
            foreach (var group in soundGroups)
            foreach (var clip in group.audioClips)
                if (clip != null && !soundLibrary.ContainsKey(clip.name))
                {
                    soundLibrary.Add(clip.name, clip);

                    // 创建音源用于播放
                    var source = gameObject.AddComponent<AudioSource>();
                    source.clip = clip;
                    source.playOnAwake = false;
                    source.volume = masterVolume;
                    audioSources.Add(clip.name, source);
                }

            // 初始化背景音乐音源
            if (backgroundMusicSource == null)
            {
                backgroundMusicSource = gameObject.AddComponent<AudioSource>();
                backgroundMusicSource.loop = true;
                backgroundMusicSource.volume = musicVolume;
            }

            // 播放默认背景音乐
            if (defaultBackgroundMusic != null) PlayBackgroundMusic(defaultBackgroundMusic);
        }

        /// <summary>
        ///     播放音效
        /// </summary>
        public void PlaySound(string clipName, bool loop = false)
        {
            if (soundLibrary.ContainsKey(clipName) && audioSources.ContainsKey(clipName))
            {
                var source = audioSources[clipName];
                source.loop = loop;
                source.Play();
            }
            else
            {
                Debug.LogWarning($"音效 {clipName} 未找到！");
            }
        }

        /// <summary>
        ///     停止音效
        /// </summary>
        public void StopSound(string clipName)
        {
            if (audioSources.ContainsKey(clipName))
            {
                var source = audioSources[clipName];
                source.Stop();
            }
        }

        /// <summary>
        ///     播放背景音乐
        /// </summary>
        public void PlayBackgroundMusic(AudioClip musicClip, bool loop = true)
        {
            if (musicClip != null)
            {
                backgroundMusicSource.clip = musicClip;
                backgroundMusicSource.loop = loop;
                backgroundMusicSource.Play();
            }
            else
            {
                Debug.LogWarning("背景音乐未指定！");
            }
        }

        /// <summary>
        ///     停止背景音乐
        /// </summary>
        public void StopBackgroundMusic()
        {
            if (backgroundMusicSource.isPlaying) backgroundMusicSource.Stop();
        }

        /// <summary>
        ///     设置音量
        /// </summary>
        public void SetVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            foreach (var source in audioSources.Values) source.volume = masterVolume;
        }

        /// <summary>
        ///     设置背景音乐音量
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (backgroundMusicSource != null) backgroundMusicSource.volume = musicVolume;
        }
    }
}