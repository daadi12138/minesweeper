using Event;
using UnityEngine;

public class DoubleClickArea : MonoBehaviour
{
    public float doubleTapThreshold = 0.3f;
    private float lastTapTime = -1f;
    private Vector2 lastTapPosition;

    void Update()
    {
        // 判断是触摸设备还是鼠标输入
        if (Input.touchCount == 1) // 只处理单点触摸
        {
            Touch touch = Input.GetTouch(0); // 获取触摸信息

            if (touch.phase == TouchPhase.Began) // 检测触摸开始
            {
                HandleTap(touch.position); // 处理触摸点击
            }
        }
        else if (Input.GetMouseButtonDown(0)) // 检测鼠标左键点击
        {
            HandleTap(Input.mousePosition); // 处理鼠标点击
        }
    }
    
    
    // 处理点击事件的通用方法
    void HandleTap(Vector2 tapPosition)
    {
        float timeSinceLastTap = Time.time - lastTapTime;
        if (timeSinceLastTap <= doubleTapThreshold) // 检查是否为双击
        {
            if (Vector2.Distance(lastTapPosition, tapPosition) < 50) // 确保两次点击的距离较近
            {
                EventDispatcher.instance.DispatcherEvent("OnReset");
            }
        }

        // 更新上次点击的信息
        lastTapTime = Time.time;
        lastTapPosition = tapPosition;
    }
}