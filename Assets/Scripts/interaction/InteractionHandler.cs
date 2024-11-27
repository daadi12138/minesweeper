using Event;
using UnityEngine;

namespace Interaction
{
    public class InteractionHandler : MonoBehaviour
    {
        [Header("交互时间设置")] public float longPressDuration = 1.0f;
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

        private Camera _mainCamera;

        private bool _isMarked;

        private void Start()
        {
            _mainCamera = Camera.main;
            if (_mainCamera == null)
                Debug.LogError(
                    "The main camera was not found. Please ensure that there is a camera with the 'MainCamera' tag in the scene.");
        }

        private void Update()
        {
            _interactionTimer += Time.deltaTime;

#if UNITY_EDITOR || UNITY_STANDALONE
            HandleMouseInput(); // PC端鼠标输入
#elif UNITY_IOS || UNITY_ANDROID
            HandleTouchInput(); // 移动端触控输入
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
                        // 检查是否可能是双击
                        if (_interactionTimer < doubleTapThreshold &&
                            Vector2.Distance(_lastTapPosition, Input.mousePosition) <= maxDoubleTapDistance)
                        {
                            _interactionState = InteractionState.DoubleTapPending;
                        }
                        else
                        {
                            // 延迟触发单击事件
                            Invoke(nameof(ExecuteSingleTap), doubleTapThreshold);
                            _interactionState = InteractionState.Idle;
                        }

                        _lastTapPosition = Input.mousePosition;
                    }

                    break;

                case InteractionState.DoubleTapPending:
                    if (_isPressing)
                    {
                        // 双击触发条件
                        if (_interactionTimer < doubleTapThreshold &&
                            Vector2.Distance(_lastTapPosition, Input.mousePosition) <= maxDoubleTapDistance)
                        {
                            CancelInvoke(nameof(ExecuteSingleTap)); // 取消单击事件
                            ExecuteDoubleTap();
                            _interactionState = InteractionState.Idle;
                        }
                    }
                    else
                    {
                        // 如果双击窗口超时，回退到单击
                        if (_interactionTimer >= doubleTapThreshold)
                        {
                            _interactionState = InteractionState.Idle;
                        }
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
                return hit.collider.gameObject == gameObject;

            return false;
        }

        private void ExecuteSingleTap()
        {
            Debug.Log("Single Tap Detected");
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnSingleTap, gameObject);
        }

        private void ExecuteDoubleTap()
        {
            Debug.Log("Double Tap Detected");
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnDoubleTap, gameObject);
        }

        private void ExecuteLongPress()
        {
            _isMarked = !_isMarked;
            Debug.Log("Long Press Detected");
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnLongPressTriggered, gameObject);
        }
    }
}