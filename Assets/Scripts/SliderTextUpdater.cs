using UnityEngine;
using UnityEngine.UI;

public class SliderTextUpdater : MonoBehaviour
{
    public Slider slider;    // 滑块
    public Text valueText;   // 显示滑块值的文本

    void Start()
    {
        // 初始化文本
        UpdateText(slider.value);

        // 添加监听器，在滑块值变化时调用 UpdateText 方法
        slider.onValueChanged.AddListener(UpdateText);
    }

    private void UpdateText(float value)
    {
        // 更新文本为滑块当前值，显示为整数
        valueText.text = value.ToString("0");
    }

    void OnDestroy()
    {
        // 移除监听器，防止内存泄漏
        slider.onValueChanged.RemoveListener(UpdateText);
    }
}