using UnityEngine;

namespace Manager
{
    public class SkyboxTransition : MonoBehaviour
    {
        public Material[] skyboxes; // 存放所有天空盒的数组
        public float transitionSpeed = 1.0f; // 渐变速度

        private int _currentSkyboxIndex; // 当前天空盒的索引
        private int _nextSkyboxIndex = 1; // 下一个天空盒的索引
        private float _lerpValue; // 用于插值的值

        private void Update()
        {
            if (skyboxes.Length < 2) return;

            if (_currentSkyboxIndex == skyboxes.Length) _currentSkyboxIndex = 0;

            // 使用PingPong实现渐变值在0到1之间变化
            _lerpValue += Time.deltaTime * transitionSpeed;
            RenderSettings.skybox = skyboxes[_currentSkyboxIndex];
            DynamicGI.UpdateEnvironment();
            
            // 检查lerpValue是否达到1，表示一次渐变完成
            if (_lerpValue >= 1f)
            {
                // 重置lerp值
                _lerpValue = 0f;

                // 更新索引到下一个天空盒
                _currentSkyboxIndex = _nextSkyboxIndex;
                _nextSkyboxIndex = (_nextSkyboxIndex + 1) % skyboxes.Length; // 循环到下一个天空盒
            }
        }
    }
}