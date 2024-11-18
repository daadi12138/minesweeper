using UnityEngine;
using UnityEngine.EventSystems;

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

    // 自动计算的缩放范围
    public float minDistance = 3f;
    public float maxDistance = 50f;

    // 垂直角度限制
    public float yMinLimit = 0f;
    public float yMaxLimit = 80f;

    private float _x = 0.0f;
    private float _y = 0.0f;
    private float _targetDistance;

    // 初始摄像机位置和角度
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _x = angles.y;
        _y = angles.x;
        _targetDistance = distance;

        initialPosition = transform.position;  // 记录初始位置
        initialRotation = transform.rotation;  // 记录初始旋转

        CalculateMaxDistance();
    }

    void Update()
    {
        // if (!IsInteractingWithUI())
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                HandleTouchInput();
            }
            else
            {
                HandleMouseInput();
                HandleKeyboardInput();
            }
        }

        HandleZoom();

        // 检测重置摄像机
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetCameraPosition();
        }
    }

    void LateUpdate()
    {
        if (target && (!Mathf.Approximately(_x, transform.eulerAngles.y) || !Mathf.Approximately(_y, transform.eulerAngles.x) || Mathf.Abs(_targetDistance - distance) > 0.1f))
        {
            _y = ClampAngle(_y, yMinLimit, yMaxLimit);
            Quaternion targetRotation = Quaternion.Euler(_y, _x, 0);
            Vector3 targetPosition = targetRotation * new Vector3(0.0f, 0.0f, -_targetDistance) + target.position;

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothing);
            transform.position = Vector3.Lerp(transform.position, targetPosition, positionSmoothing);
        }
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButton(0))
        {
            _x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
            _y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                _x += touch.deltaPosition.x * xSpeed * Time.deltaTime * 0.01f;
                _y -= touch.deltaPosition.y * ySpeed * Time.deltaTime * 0.01f;
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            Vector2 prevTouch0Pos = touch0.position - touch0.deltaPosition;
            Vector2 prevTouch1Pos = touch1.position - touch1.deltaPosition;
            float prevTouchDeltaMag = (prevTouch0Pos - prevTouch1Pos).magnitude;
            float touchDeltaMag = (touch0.position - touch1.position).magnitude;

            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;
            _targetDistance = Mathf.Clamp(_targetDistance + deltaMagnitudeDiff * zoomSensitivity * 0.01f, minDistance, maxDistance);
        }
    }

    void HandleKeyboardInput()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            _x -= xSpeed * Time.deltaTime * 0.5f;
        
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            _x += xSpeed * Time.deltaTime * 0.5f;
        
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            _y += ySpeed * Time.deltaTime * 0.5f;
        
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            _y -= ySpeed * Time.deltaTime * 0.5f;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f)
        {
            _targetDistance = Mathf.Clamp(_targetDistance - scroll * zoomSensitivity, minDistance, maxDistance);
        }
        distance = Mathf.Lerp(distance, _targetDistance, Time.deltaTime * zoomSensitivity);
    }

    void CalculateMaxDistance()
    {
        Renderer targetRenderer = target.GetComponent<Renderer>();
        if (targetRenderer != null)
        {
            float objectSize = targetRenderer.bounds.extents.magnitude;
            maxDistance = Mathf.Max(maxDistance, objectSize * 2.5f);
        }
    }

    static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360) angle += 360;
        if (angle > 360) angle -= 360;
        return Mathf.Clamp(angle, min, max);
    }

    // 检测是否在与 UI 交互
    private bool IsInteractingWithUI()
    {
        // 检测鼠标指针是否正在一个 UI 元素上
        return EventSystem.current.IsPointerOverGameObject();
    }

    // 重置摄像机位置和旋转
    private void ResetCameraPosition()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        _x = initialRotation.eulerAngles.y;
        _y = initialRotation.eulerAngles.x;
        _targetDistance = distance;
    }
}
