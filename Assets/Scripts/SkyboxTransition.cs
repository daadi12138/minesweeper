using UnityEngine;

public class SkyboxTransition : MonoBehaviour
{
    public Material[] skyboxes; // 存放所有天空盒的数组
    public float transitionSpeed = 1.0f; // 渐变速度

    private int currentSkyboxIndex = 0; // 当前天空盒的索引
    private int nextSkyboxIndex = 1; // 下一个天空盒的索引
    private float lerpValue = 0f; // 用于插值的值

    void Update()
    {
        if (skyboxes.Length < 2) return;

        if (currentSkyboxIndex == skyboxes.Length) currentSkyboxIndex = 0;

        // 使用PingPong实现渐变值在0到1之间变化
        lerpValue += Time.deltaTime * transitionSpeed;
        GetComponent<Skybox>().material.Lerp(skyboxes[currentSkyboxIndex], skyboxes[nextSkyboxIndex], lerpValue);

        // 检查lerpValue是否达到1，表示一次渐变完成
        if (lerpValue >= 1f)
        {
            // 重置lerp值
            lerpValue = 0f;

            // 更新索引到下一个天空盒
            currentSkyboxIndex = nextSkyboxIndex;
            nextSkyboxIndex = (nextSkyboxIndex + 1) % skyboxes.Length; // 循环到下一个天空盒
        }
    }
}