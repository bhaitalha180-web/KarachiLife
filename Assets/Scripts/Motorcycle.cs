using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Motorcycle : MonoBehaviour
{
    public TouchPad stick, gas, brake;
    public Transform body;   // visual only, leans in turns
    public GameObject rider;
    public float topSpeed = 18f, acceleration = 7f, braking = 14f, turnRate = 80f;
    public bool Driven;
    public float Speed { get; private set; }
    CharacterController cc; float fall;

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (Time.timeScale == 0) return;
        float dt = Time.deltaTime, v = Input.GetAxisRaw("Vertical");
        bool go = Driven && (gas.Held || v > 0), stop = Driven && (brake.Held || v < 0);
        float steer = Driven ? Mathf.Clamp(stick.Value.x + Input.GetAxisRaw("Horizontal"), -1, 1) : 0;

        if (stop) Speed = Mathf.MoveTowards(Speed, -2f, (Speed > 0 ? braking : 3f) * dt);
        else if (go) Speed = Mathf.MoveTowards(Speed, topSpeed, acceleration * dt);
        else Speed = Mathf.MoveTowards(Speed, 0, 3f * dt);

        transform.Rotate(0, steer * turnRate * Mathf.Clamp(Speed / 4f, -1, 1) * dt, 0);
        fall = cc.isGrounded ? -2f : fall - 20f * dt;
        var flags = cc.Move((transform.forward * Speed + Vector3.up * fall) * dt);
        if ((flags & CollisionFlags.Sides) != 0) Speed = Mathf.MoveTowards(Speed, 0, 30f * dt);
        body.localRotation = Quaternion.Euler(0, 0, -steer * Mathf.Clamp01(Speed / topSpeed) * 30f);
    }

    public void Stop() { Speed = 0; }
}
