using Event;
using UnityEngine;

public class LongPressHandler : MonoBehaviour
{
    [Header("长按时间设置")]
    public float longPressDuration = 1.0f;

    private bool _isPressing;
    private float _pressTimer;
    private bool _longPressTriggered;

    public GameObject[] blockMarkeds;
    private bool _isMarked = false;

    private Camera _mainCamera;
    private Vector2 lastTapPosition;
    private string _tag;

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        CheckInput();
        CheckLongPress();
    }

    private void CheckInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (IsObjectHitByRay())
            {
                _isPressing = true;
                _pressTimer = 0f;
                _longPressTriggered = false;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            _isPressing = false;
            _pressTimer = 0f;
            _longPressTriggered = false;
        }

        if (Input.touchCount > 0)
        {
            var touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began && IsObjectHitByRay())
            {
                _isPressing = true;
                _pressTimer = 0f;
                _longPressTriggered = false;
            }
            else if (touch.phase is TouchPhase.Ended or TouchPhase.Canceled)
            {
                _isPressing = false;
                _pressTimer = 0f;
                _longPressTriggered = false;
            }
        }
    }

    private void CheckLongPress()
    {
        if (_isPressing)
        {
            _pressTimer += Time.deltaTime;
            if (_pressTimer >= longPressDuration && !_longPressTriggered)
            {
                _longPressTriggered = true;
                TriggerIsMarked();
            }
        }
    }

    private bool IsObjectHitByRay()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            return hit.collider.gameObject == gameObject;
        }
        return false;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void TriggerIsMarked()
    {
        _isMarked = !_isMarked;
        SetMark();

        EventDispatcher.instance.DispatcherEvent("OnLongPressTriggered", gameObject);
    }

    private void SetMark()
    {
        foreach (var blockMarked in blockMarkeds)
        {
            if (blockMarked != null) blockMarked.SetActive(_isMarked);
        }

        if (_isMarked)
        {
            _tag = gameObject.tag;
            gameObject.tag = "MineMark";
        }
        else
        {
            gameObject.tag = _tag;
        }
        
    }
}