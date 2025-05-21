using Event;
using UnityEngine;

namespace Manager
{
    public class CameraController : MonoBehaviour
    {
        public Transform target;

        // 摄像机距离和旋转速度
        public float distance = 20.0f;
        public float xSpeed = 250.0f;
        public float ySpeed = 120.0f;

        // 缩放和平滑参数
        public float zoomSensitivity = 5.0f;
        public float positionSmoothing = 0.05f;
        public float rotationSmoothing = 0.05f;

        // 缩放范围
        public float minDistance = 3f;
        public float maxDistance = 50f;

        // 垂直角度限制
        public float yMinLimit = -20f;
        public float yMaxLimit = 80f;

        private float _targetDistance;

        // 初始摄像机位置和角度
        private Vector3 _initialPosition;
        private Quaternion _initialRotation;
        private Quaternion _currentRotation;

        private void Start()
        {
            //初始化旋转
            _initialRotation = transform.rotation;
            _currentRotation = _initialRotation;
            
            //初始化位置
            _initialPosition = transform.position;
            
            // 初始化缩放
            _targetDistance = distance;
            
            // 计算目标物体的最大距离
            CalculateMaxDistance();
            
            EventDispatcher.instance.Regist(GameEvents.OnGameCompleted, OnResetCameraPosition);
        }

        private void Update()
        {
            if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
            {
                HandleTouchInput();
            }
            else
            {
                HandleMouseInput();
                HandleKeyboardInput();
            }
            
            HandleZoom();
            
            // 检测重置摄像机
            if (Input.GetKeyDown(KeyCode.R)) ResetCameraPosition();
        }

        private void OnDestroy()
        {
            EventDispatcher.instance.UnRegist(GameEvents.OnGameCompleted, OnResetCameraPosition);
        }

        private void LateUpdate()
        {
            if (target)
            {
                // 获取当前旋转的欧拉角并限制垂直角度
                var eulerAngles = _currentRotation.eulerAngles;
                float yAngle = Mathf.Clamp(eulerAngles.y, yMinLimit, yMaxLimit);
                var clampedRotation = Quaternion.Euler(eulerAngles.x, yAngle, eulerAngles.z);

                // 计算目标位置
                var targetPosition = clampedRotation * new Vector3(0, 0, -_targetDistance) + target.position;

                // 平滑过渡
                transform.rotation = Quaternion.Slerp(transform.rotation, clampedRotation, rotationSmoothing);
                transform.position = Vector3.Lerp(transform.position, targetPosition, positionSmoothing);
            }
        }

        private void HandleMouseInput()
        {
            if (Input.GetMouseButton(0))
            {
                float dx = Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
                float dy = -Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;

                // 相对旋转
                var deltaRotation = Quaternion.Euler(dy, dx, 0);
                _currentRotation *= deltaRotation;
            }
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 1)
            {
                var touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Moved)
                {
                    float dx = touch.deltaPosition.x * xSpeed * Time.deltaTime * 0.01f;
                    float dy = -touch.deltaPosition.y * ySpeed * Time.deltaTime * 0.01f;

                    var deltaRotation = Quaternion.Euler(dy, dx, 0);
                    _currentRotation *= deltaRotation;
                }
            }
            else if (Input.touchCount == 2)
            {
                var touch0 = Input.GetTouch(0);
                var touch1 = Input.GetTouch(1);

                var prevTouch0Pos = touch0.position - touch0.deltaPosition;
                var prevTouch1Pos = touch1.position - touch1.deltaPosition;
                var prevTouchDeltaMag = (prevTouch0Pos - prevTouch1Pos).magnitude;
                var touchDeltaMag = (touch0.position - touch1.position).magnitude;

                var deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;
                _targetDistance = Mathf.Clamp(_targetDistance + deltaMagnitudeDiff * zoomSensitivity * 0.01f, minDistance, maxDistance);
            }
        }

        private void HandleKeyboardInput()
        {
            float dx = 0f;
            float dy = 0f;

            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) dx -= 1f;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) dx += 1f;
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) dy += 1f;
            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) dy -= 1f;

            if (dx != 0 || dy != 0)
            {
                dx *= xSpeed * Time.deltaTime * 0.5f;
                dy *= ySpeed * Time.deltaTime * 0.5f;

                var deltaRotation = Quaternion.Euler(dy, dx, 0);
                _currentRotation *= deltaRotation;
            }
        }

        private void HandleZoom()
        {
            var scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0.0f)
                _targetDistance = Mathf.Clamp(_targetDistance - scroll * zoomSensitivity, minDistance, maxDistance);

            // 插值缩放
            distance = Mathf.Lerp(distance, _targetDistance, Time.deltaTime * zoomSensitivity);

            // 添加碰撞检测，确保相机不会穿越物体
            if (Physics.Raycast(transform.position, -transform.forward, out var hit, _targetDistance))
            {
                _targetDistance = hit.distance; // 根据碰撞调整距离
            }
        }

        private void CalculateMaxDistance()
        {
            var targetRenderer = target.GetComponent<Renderer>();
            if (targetRenderer)
            {
                var objectSize = targetRenderer.bounds.extents.magnitude;
                maxDistance = Mathf.Max(maxDistance, objectSize * 2.5f);
            }
        }

        private void ResetCameraPosition()
        {
            // 重置相机位置和旋转
            transform.position = _initialPosition;
            transform.rotation = _initialRotation;

            _currentRotation = _initialRotation;
            _targetDistance = distance;
        }
        
        private void OnResetCameraPosition(params object[] objects)
        {
            ResetCameraPosition();
            
            // 计算目标物体的最大距离
            // CalculateMaxDistance();
        }
    }
}