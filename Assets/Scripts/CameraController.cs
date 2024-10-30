using UnityEngine;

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

    // 垂直角度限制
    public float yMinLimit = -80f;
    public float yMaxLimit = 80f;

    private float _x = 0.0f;
    private float _y = 0.0f;
    private float _targetDistance;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _x = angles.y;
        _y = angles.x;
        _targetDistance = distance;
    }

    void Update()
    {
        HandleMouseInput();
        HandleKeyboardInput();
        HandleZoom();
    }

    void LateUpdate()
    {
        if (target)
        {
            _y = ClampAngle(_y, yMinLimit, yMaxLimit); // 限制垂直角度
            Quaternion targetRotation = Quaternion.Euler(_y, _x, 0); // 计算旋转
            Vector3 targetPosition = targetRotation * new Vector3(0.0f, 0.0f, -_targetDistance) + target.position;

            // 平滑调整相机位置和旋转
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothing);
            transform.position = Vector3.Lerp(transform.position, targetPosition, positionSmoothing);
        }
    }

    void HandleMouseInput()
    {
        // 鼠标左键控制旋转
        if (Input.GetMouseButton(0))
        {
            _x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
            _y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;
        }
    }

    void HandleKeyboardInput()
    {
        // 增加键盘控制旋转（方向键或WASD）
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            _x -= xSpeed * Time.deltaTime * 0.5f;
        }
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            _x += xSpeed * Time.deltaTime * 0.5f;
        }
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            _y += ySpeed * Time.deltaTime * 0.5f;
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            _y -= ySpeed * Time.deltaTime * 0.5f;
        }
    }

    void HandleZoom()
    {
        // 鼠标滚轮控制缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f)
        {
            _targetDistance = Mathf.Clamp(_targetDistance - scroll * zoomSensitivity, 3f, 18.5f);
        }
        // 平滑缩放
        distance = Mathf.Lerp(distance, _targetDistance, Time.deltaTime * zoomSensitivity);
    }

    static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360) angle += 360;
        if (angle > 360) angle -= 360;
        return Mathf.Clamp(angle, min, max);
    }
}