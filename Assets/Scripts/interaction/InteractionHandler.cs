using Event;
using UnityEngine;

namespace Interaction
{
    public class InteractionHandler : MonoBehaviour
    {
        [Header("交互时间设置")] 
        public float longPressDuration = 1.0f; // 长按触发时间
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
            _mainCamera = Camera.main; // 初始化主摄像机
            if (_mainCamera == null)
            {
                Debug.LogError("未找到主摄像机，请确保场景中存在带有 'MainCamera' 标签的摄像机。");
            }
        }

        private void Update()
        {
            _interactionTimer += Time.deltaTime; // 更新计时器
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

            if (Input.GetMouseButtonUp(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase is TouchPhase.Ended or TouchPhase.Canceled))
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
                    break;

                case InteractionState.SingleTapPending:
                    if (_isPressing && _interactionTimer >= longPressDuration)
                    {
                        _interactionState = InteractionState.LongPressing;
                        ExecuteLongPress();
                    }
                    else if (!_isPressing && _interactionTimer < doubleTapThreshold)
                    {
                        _interactionState = InteractionState.DoubleTapPending;
                    }
                    else if (!_isPressing && _interactionTimer >= doubleTapThreshold)
                    {
                        ExecuteSingleTap();
                        _interactionState = InteractionState.Idle;
                    }

                    break;

                case InteractionState.DoubleTapPending:
                    if (_isPressing && _interactionTimer < doubleTapThreshold)
                    {
                        ExecuteDoubleTap();
                        _interactionState = InteractionState.Idle;
                    }
                    else if (_interactionTimer >= doubleTapThreshold)
                    {
                        _interactionState = InteractionState.Idle;
                    }

                    break;

                case InteractionState.LongPressing:
                    break;
            }
        }

        private bool IsObjectHitByRay()
        {
            if (_mainCamera == null) return false;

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
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnSingleTap, gameObject);
        }

        private void ExecuteDoubleTap()
        {
            Debug.Log("双击事件触发");
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnDoubleTap);
        }

        private void ExecuteLongPress()
        {
            Debug.Log("长按事件触发");
            _longPressTriggered = true;
            _isMarked = !_isMarked;

            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnLongPressTriggered, gameObject);
        }
    }
}
