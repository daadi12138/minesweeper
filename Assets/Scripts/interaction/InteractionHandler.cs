using Event;
using UnityEngine;

namespace interaction
{
    public class InteractionHandler : MonoBehaviour
    {
        [Header("交互时间设置")] public float longPressDuration = 1.0f; // 长按触发时间
        public float doubleTapThreshold = 0.3f; // 双击检测时间阈值

        private enum InteractionState
        {
            Idle,
            SingleTapPending,
            DoubleTapPending,
            LongPressing
        }

        private InteractionState _interactionState = InteractionState.Idle;

        private float _interactionTimer = 0f;
        private bool _isPressing = false;
        private bool _longPressTriggered = false;

        private Camera _mainCamera;

        private bool _isMarked = false;

        private void Start()
        {
            _mainCamera = Camera.main;
        }

        private void Update()
        {
            _interactionTimer += Time.deltaTime;
            HandleInput();
            HandleInteractionState();
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                if (IsObjectHitByRay())
                {
                    _isPressing = true;
                    _interactionState = InteractionState.SingleTapPending;
                    _interactionTimer = 0f;
                    _longPressTriggered = false;
                }
            }

            if (Input.GetMouseButtonUp(0) || (Input.touchCount > 0 &&
                                              Input.GetTouch(0).phase is TouchPhase.Ended or TouchPhase.Canceled))
            {
                _isPressing = false;

                // 如果处于长按中，抬起后重置状态
                if (_interactionState == InteractionState.LongPressing)
                {
                    _interactionState = InteractionState.Idle;
                }
            }
        }

        private void HandleInteractionState()
        {
            switch (_interactionState)
            {
                case InteractionState.Idle:
                    // 空闲状态，不处理任何交互逻辑
                    break;

                case InteractionState.SingleTapPending:
                    if (_isPressing && _interactionTimer >= longPressDuration)
                    {
                        // 触发长按逻辑
                        _interactionState = InteractionState.LongPressing;
                        ExecuteLongPress();
                    }
                    else if (!_isPressing && _interactionTimer < doubleTapThreshold)
                    {
                        // 抬起后，短时间内等待双击判定
                        _interactionState = InteractionState.DoubleTapPending;
                    }
                    else if (!_isPressing && _interactionTimer >= doubleTapThreshold)
                    {
                        // 单击确认
                        ExecuteSingleTap();
                        _interactionState = InteractionState.Idle;
                    }

                    break;

                case InteractionState.DoubleTapPending:
                    if (_isPressing && _interactionTimer < doubleTapThreshold)
                    {
                        // 双击确认
                        ExecuteDoubleTap();
                        _interactionState = InteractionState.Idle;
                    }
                    else if (_interactionTimer >= doubleTapThreshold)
                    {
                        // 超时，回到空闲状态
                        _interactionState = InteractionState.Idle;
                    }

                    break;

                case InteractionState.LongPressing:
                    // 长按中保持状态，直到用户松开
                    break;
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

        private void ExecuteSingleTap()
        {
            Debug.Log("单击事件触发");
            EventDispatcher.instance.DispatcherEvent("OnSingleTap", gameObject);
        }

        private void ExecuteDoubleTap()
        {
            Debug.Log("双击事件触发");
            EventDispatcher.instance.DispatcherEvent("OnReset");
        }

        private void ExecuteLongPress()
        {
            Debug.Log("长按事件触发");
            _longPressTriggered = true;
            _isMarked = !_isMarked;
            EventDispatcher.instance.DispatcherEvent("OnLongPressTriggered", gameObject);
        }
    }
}