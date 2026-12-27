using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public TouchPad stick;
    public Transform cam;
    public float walkSpeed = 2f, runSpeed = 5.5f;
    CharacterController cc; float fall;

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (Time.timeScale == 0) return;
        Vector2 i = stick.Value + new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        i = Vector2.ClampMagnitude(i, 1f);
        Vector3 dir = Quaternion.Euler(0, cam.eulerAngles.y, 0) * new Vector3(i.x, 0, i.y);
        // Push the stick to its edge (or hold Shift) to run.
        bool run = i.magnitude > 0.9f || Input.GetKey(KeyCode.LeftShift);
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12f * Time.deltaTime);
        fall = cc.isGrounded ? -2f : fall - 20f * Time.deltaTime;
        cc.Move((dir * (run ? runSpeed : walkSpeed) + Vector3.up * fall) * Time.deltaTime);
    }
}
