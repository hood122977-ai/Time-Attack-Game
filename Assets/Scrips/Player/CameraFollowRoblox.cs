using UnityEngine;

public class CameraFollowRoblox : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 15f;
    public float rotationSpeed = 200f;

    public float zoomMinDistance = 0.1f;
    public float zoomMaxDistance = 5f;

    public Vector3 thirdPersonOffset = new Vector3(0.5f, 1.0f, -2.5f);
    public Vector3 firstPersonOffset = new Vector3(0f, 1.6f, 0.15f); // 눈 위치 근처

    private float currentDistance;
    private float cameraAngle = 0f;
    private float cameraVerticalAngle = 0f;

    private bool isFirstPerson = false; 

    void Start()
    {
        currentDistance = thirdPersonOffset.magnitude;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 초기 시점 각도
        cameraAngle = 0f;
        cameraVerticalAngle = -20f;
    }

    void Update()
    {
        HandleZoom();
        HandleRotation();
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            currentDistance = Mathf.Clamp(currentDistance - scroll * 2f, zoomMinDistance, zoomMaxDistance);
            isFirstPerson = currentDistance <= zoomMinDistance;
        }
    }

    void HandleRotation()
    {
        if (!Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            cameraAngle += mouseX;
            cameraVerticalAngle -= mouseY;
            cameraVerticalAngle = Mathf.Clamp(cameraVerticalAngle, -60f, 60f);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Quaternion horizontalRotation = Quaternion.Euler(0f, cameraAngle, 0f);
        Quaternion fullRotation = Quaternion.Euler(cameraVerticalAngle, cameraAngle, 0f);

        if (isFirstPerson)
        {
            // 눈 위치 기준으로 정확히 고정
            Vector3 eyePosition = target.position + new Vector3(0, 1.6f, 0);
            transform.position = eyePosition;
            transform.rotation = fullRotation;
        }
        else
        {
            // 3인칭 카메라 위치 계산
            Vector3 offset = fullRotation * (thirdPersonOffset.normalized * currentDistance);
            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.MoveTowards(transform.position, desiredPosition, smoothSpeed);
            transform.LookAt(target.position + Vector3.up * 1.0f);
        }
    }
}
