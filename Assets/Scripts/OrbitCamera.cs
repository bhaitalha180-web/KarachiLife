using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public TouchPad look;
    public bool followHeading;
    public float distance = 4.5f, sensitivity = 0.18f;
    float yaw, pitch = 18f, idle;

    void LateUpdate()
    {
        if (Time.timeScale == 0) { look.TakeLook(); return; }
        Vector2 d = look.TakeLook();
        idle = d == Vector2.zero ? idle + Time.deltaTime : 0;
        yaw += d.x * sensitivity;
        pitch = Mathf.Clamp(pitch - d.y * sensitivity, -5f, 60f);
        if (followHeading && idle > 1f)
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, 3f * Time.deltaTime);

        Vector3 pivot = target.position + Vector3.up * 1.5f;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 back = rot * Vector3.back;
        float dist = distance;
        if (Physics.SphereCast(pivot, 0.25f, back, out var hit, distance, ~0, QueryTriggerInteraction.Ignore))
            dist = hit.distance;
        transform.SetPositionAndRotation(pivot + back * dist, rot);
    }
}
