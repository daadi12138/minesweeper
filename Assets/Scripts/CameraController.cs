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

    // 缩放范围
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

        initialPosition = transform.position; // 记录初始位置
        initialRotation = transform.rotation; // 记录初始旋转

        CalculateMaxDistance();
    }

    void Update()
    {
        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        {
            HandleTouchInput();
            HandleTouchClick(); // 检测触摸点击
        }
        else
        {
            HandleMouseInput();
            HandleMouseClick(); // 检测鼠标点击
            HandleKeyboardInput();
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
        if (target)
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

    void HandleMouseClick()
    {
        if (Input.GetMouseButtonDown(0)) // 左键点击
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                FocusOnObject(hit.transform);
            }
        }
    }

    void HandleTouchClick()
    {
        if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began) // 单指点击
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                FocusOnObject(hit.transform);
            }
        }
    }

    void FocusOnObject(Transform focusTarget)
    {
        target = focusTarget;

        // 动态调整距离
        Renderer targetRenderer = target.GetComponent<Renderer>();
        if (targetRenderer != null)
        {
            float objectSize = targetRenderer.bounds.extents.magnitude;
            _targetDistance = Mathf.Clamp(objectSize * 2f, minDistance, maxDistance);
        }
        else
        {
            _targetDistance = Mathf.Clamp(10f, minDistance, maxDistance); // 默认距离
        }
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

    private bool IsInteractingWithUI()
    {
        return EventSystem.current.IsPointerOverGameObject() || 
               (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId));
    }

    private void ResetCameraPosition()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        _x = initialRotation.eulerAngles.y;
        _y = initialRotation.eulerAngles.x;
        _targetDistance = distance;
    }
}
