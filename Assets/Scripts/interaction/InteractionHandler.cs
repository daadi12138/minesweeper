using Event;
using UnityEngine;

namespace Interaction
{
    public class InteractionHandler : MonoBehaviour
    {
        [Header("交互时间设置")] 
        public float longPressDuration = 1.0f;
        public float doubleTapThreshold = 0.3f;
        public float maxDoubleTapDistance = 50.0f;
        public float maxLongPressMoveDistance = 10.0f;

        private Vector3 _initialPressPosition = Vector3.zero;
        private Vector3 _lastTapPosition = Vector3.zero;

        private enum InteractionState
        {
            Idle,
            SingleTapPending,
            DoubleTapPending,
            LongPressing
        }

        private InteractionState _interactionState = InteractionState.Idle;
        private float _interactionTimer;
        private bool _isPressing;
        private bool _isDoubleTap; // 标记是否为双击
        private Camera _mainCamera;

        private void Start()
        {
            _mainCamera = Camera.main;
            if (_mainCamera == null)
                Debug.LogError("Main Camera not found. Ensure a camera is tagged as 'MainCamera'.");
        }

        private void Update()
        {
            _interactionTimer += Time.deltaTime;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
            HandleMouseInput();
#elif UNITY_IOS || UNITY_ANDROID
            HandleTouchInput();
#endif

            HandleInteractionState();
        }

        private void HandleMouseInput()
        {
            if (Input.GetMouseButtonDown(0) && IsObjectHitByRay())
            {
                _initialPressPosition = Input.mousePosition;
                HandlePressStart();
            }

            if (Input.GetMouseButtonUp(0))
            {
                _isPressing = false;
                if (_interactionState == InteractionState.LongPressing)
                    _interactionState = InteractionState.Idle;
            }
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount > 0)
            {
                var touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began && IsObjectHitByRay())
                {
                    _initialPressPosition = touch.position;
                    HandlePressStart();
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    _isPressing = false;
                    if (_interactionState == InteractionState.LongPressing)
                        _interactionState = InteractionState.Idle;
                }
            }
        }

        private void HandlePressStart()
        {
            switch (_interactionState)
            {
                case InteractionState.Idle:
                    _interactionState = InteractionState.SingleTapPending;
                    _interactionTimer = 0f;
                    _isPressing = true;
                    _isDoubleTap = false; // 重置双击标志
                    break;
                case InteractionState.DoubleTapPending:
                case InteractionState.SingleTapPending:
                    _isPressing = true;
                    break;
            }
        }

        private void HandleInteractionState()
        {
            switch (_interactionState)
            {
                case InteractionState.Idle:
                    break;

                case InteractionState.SingleTapPending:
                    if (_isPressing)
                    {
                        // 检测长按
                        if (_interactionTimer >= longPressDuration &&
                            Vector2.Distance(_initialPressPosition, Input.mousePosition) <= maxLongPressMoveDistance)
                        {
                            _interactionState = InteractionState.LongPressing;
                            ExecuteLongPress();
                        }
                    }
                    else
                    {
                        // 松开后判断是否为双击
                        if (!_isDoubleTap && 
                            _interactionTimer < doubleTapThreshold && 
                            Vector2.Distance(_lastTapPosition, Input.mousePosition) <= maxDoubleTapDistance)
                        {
                            _interactionState = InteractionState.DoubleTapPending;
                            _isDoubleTap = true;
                        }
                        else if (_interactionTimer >= doubleTapThreshold)
                        {
                            // 单击事件触发
                            ExecuteSingleTap();
                            _interactionState = InteractionState.Idle;
                        }

                        _lastTapPosition = Input.mousePosition;
                    }
                    break;

                case InteractionState.DoubleTapPending:
                    if (_isPressing)
                    {
                        if (_interactionTimer < doubleTapThreshold &&
                            Vector2.Distance(_lastTapPosition, Input.mousePosition) <= maxDoubleTapDistance)
                        {
                            ExecuteDoubleTap();
                            _interactionState = InteractionState.Idle;
                        }
                    }
                    else if (_interactionTimer >= doubleTapThreshold)
                    {
                        // 双击窗口超时，回退到单击事件
                        ExecuteSingleTap();
                        _interactionState = InteractionState.Idle;
                    }
                    break;

                case InteractionState.LongPressing:
                    break;
            }
        }

        private bool IsObjectHitByRay()
        {
            if (!_mainCamera) return false;

            var ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit))
            {
                if (hit.collider.gameObject.CompareTag("Mine") || hit.collider.gameObject.CompareTag("Block"))
                {
                    return hit.collider.gameObject == gameObject;
                }
            }

            ExecuteEmptySingleTap();
            return false;
        }

        private void ExecuteSingleTap()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnSingleTap, gameObject);
        }

        private void ExecuteDoubleTap()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnDoubleTap, gameObject);
        }

        private void ExecuteLongPress()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnLongPressTriggered, gameObject);
        }
        
        private void ExecuteEmptySingleTap()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnEmptySingleTap);
        }
    }
}