using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Slider xSlider, ySlider, zSlider;
    public Text xText, yText, zText;
    public Button generateButton;

    private void Start()
    {
        // 初始化滑块数值和文本
        xSlider.value = ySlider.value = zSlider.value = 5;
        UpdateTextValues();

        // 按钮点击事件
        generateButton.onClick.AddListener(OnGenerateButtonClick);
    }

    private void UpdateTextValues()
    {
        xText.text = $"{xSlider.value}";
        yText.text = $"{ySlider.value}";
        zText.text = $"{zSlider.value}";
    }

    private void OnGenerateButtonClick()
    {
        int xCount = (int)xSlider.value;
        int yCount = (int)ySlider.value;
        int zCount = (int)zSlider.value;

        FindObjectOfType<GridManager>().GenerateNewGrid(xCount, yCount, zCount);
    }
}