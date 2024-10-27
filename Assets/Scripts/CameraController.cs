using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;

    // 摄像机距离和旋转速度
    public float distance = 20.0f;
    public float xSpeed = 2500.0f;
    public float ySpeed = 2500.0f;

    // 缩放和过渡参数
    public float zoomSensitivity = 5.0f;
    public float positionSmoothing = 5.0f;
    public float rotationSmoothing = 5.0f;

    // 调整后的垂直角度限制，避免极限角度导致反转
    public float yMinLimit = -80f;
    public float yMaxLimit = 80f;

    private float _x = 0.0f;
    private float _y = 0.0f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _x = angles.y;
        _y = angles.x;
    }

    void Update()
    {
        // 鼠标左键旋转
        if (Input.GetMouseButton(0))
        {
            _x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
            _y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;
        }

        // 鼠标滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f)
        {
            distance = Mathf.Clamp(distance - scroll * zoomSensitivity, 3f, 18.5f);
        }
    }

    void LateUpdate()
    {
        if (target)
        {
            _y = ClampAngle(_y, yMinLimit, yMaxLimit); // 限制垂直角度避免反转
            Quaternion rotation = Quaternion.Euler(_y, _x, 0); // 计算旋转
            Vector3 desiredPosition = rotation * new Vector3(0.0f, 0.0f, -distance) + target.position;

            // 平滑调整相机位置和旋转
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * rotationSmoothing);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * positionSmoothing);
        }
    }

    static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360) angle += 360;
        if (angle > 360) angle -= 360;
        return Mathf.Clamp(angle, min, max);
    }
}
