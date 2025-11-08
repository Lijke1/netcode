using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;

    public float distance = 4.5f;
    public float mouseSensitivity = 200f;
    public float minPitch = -20f;
    public float maxPitch = 70f;

    private float yaw;
    private float pitch = 10f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // ------------------ STARY INPUT ------------------
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        // --------------------------------------------------

        yaw += mouseX;
        pitch = Mathf.Clamp(pitch - mouseY, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        transform.position = target.position + offset + Vector3.up * 1.5f;
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    public void SetTarget(Transform t) => target = t;
}