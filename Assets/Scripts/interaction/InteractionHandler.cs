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
            HandleInput();
            HandleInteractionState();
        }

        private void HandleInput()
        {
            if (Input.touchCount > 0)
            {
                // 触摸控制
                Touch firstTouch = Input.GetTouch(0);
                if (firstTouch.phase == TouchPhase.Began)
                {
                    var mousePosition = firstTouch.position;
                    if (IsObjectHitByRay() && Input.touchCount == 1)
                    {
                        _initialPressPosition = mousePosition;
                        switch (_interactionState)
                        {
                            case InteractionState.Idle:
                                _interactionState = InteractionState.SingleTapPending;
                                _interactionTimer = 0f;
                                _isPressing = true;
                                break;
                            case InteractionState.DoubleTapPending or InteractionState.SingleTapPending:
                                _isPressing = true;
                                break;
                        }
                    }
                }

                if (firstTouch.phase is TouchPhase.Ended or TouchPhase.Canceled)
                {
                    _isPressing = false;

                    if (_interactionState == InteractionState.LongPressing) _interactionState = InteractionState.Idle;
                }
            }
            else
            {
                //鼠标操作
                if (Input.GetMouseButtonDown(0))
                {
                    if (IsObjectHitByRay())
                    {
                        switch (_interactionState)
                        {
                            case InteractionState.Idle:
                                _interactionState = InteractionState.SingleTapPending;
                                _interactionTimer = 0f;
                                _isPressing = true;
                                break;
                            case InteractionState.DoubleTapPending or InteractionState.SingleTapPending:
                                _isPressing = true;
                                break;
                        }
                    }
                }

                if (Input.GetMouseButtonUp(0))
                {
                    _isPressing = false;

                    if (_interactionState == InteractionState.LongPressing) _interactionState = InteractionState.Idle;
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
                    if (_isPressing)
                    {
                        Vector3 clickPosition = Input.mousePosition;
                        if (Input.touchCount == 0)
                        {
                            clickPosition = Vector3.zero;
                        }
                        // 用户在按下时，判断是否达到长按阈值
                        if (_interactionTimer >= longPressDuration &&
                            Vector2.Distance(_initialPressPosition, clickPosition) <= maxLongPressMoveDistance)
                        {
                            _interactionState = InteractionState.LongPressing;
                            ExecuteLongPress();
                        }
                    }
                    else
                    {
                        // 用户松开后，判断是否属于双击或者单击
                        if (_interactionTimer < doubleTapThreshold &&
                            Vector2.Distance(_lastTapPosition, Input.mousePosition) <= maxDoubleTapDistance)
                        {
                            _interactionState = InteractionState.DoubleTapPending;
                        }
                        else
                        {
                            ExecuteSingleTap();
                            _interactionState = InteractionState.Idle;
                        }

                        _lastTapPosition = Input.mousePosition;
                    }

                    break;
                case InteractionState.DoubleTapPending:
                    if (_isPressing)
                    {
                        // 如果检测到第二次点击且时间在双击阈值内，触发双击事件
                        if (_interactionTimer < doubleTapThreshold &&
                            Vector2.Distance(_lastTapPosition, Input.mousePosition) <= maxDoubleTapDistance)
                        {
                            ExecuteDoubleTap();
                            _interactionState = InteractionState.Idle;
                        }
                    }
                    else
                    {
                        // 如果等待超时且没有第二次点击，则触发单击并返回 Idle 状态
                        if (_interactionTimer >= doubleTapThreshold)
                        {
                            ExecuteSingleTap();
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

            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out var hit))
                {
                    return hit.collider.gameObject == gameObject;
                }
            }

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    Ray ray = _mainCamera.ScreenPointToRay(touch.position);
                    if (Physics.Raycast(ray, out var hit))
                    {
                        return hit.collider.gameObject == gameObject;
                    }
                }
            }

            return false;
        }

        private void ExecuteSingleTap()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnSingleTap, gameObject);
        }

        private void ExecuteDoubleTap()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnDoubleTap);
        }
        
        private void ExecuteDoubleTapEmptyArea()
        {
            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnDoubleTapEmptyArea);
        }

        private void ExecuteLongPress()
        {
            _isMarked = !_isMarked;

            EventDispatcher.instance.DispatcherEvent(InteractionEvents.OnLongPressTriggered, gameObject);
        }
    }
}