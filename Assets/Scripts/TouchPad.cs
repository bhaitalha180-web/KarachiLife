using UnityEngine;
using UnityEngine.EventSystems;

// One component for joystick, hold button and camera drag area.
public class TouchPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public enum Kind { Joystick, Button, Look }
    public Kind kind;
    public RectTransform knob;
    public Vector2 Value { get; private set; }
    public bool Held { get; private set; }
    Vector2 look; int finger = int.MinValue;

    public Vector2 TakeLook() { var v = look; look = Vector2.zero; return v; }

    public void OnPointerDown(PointerEventData e)
    {
        if (Held) return;
        Held = true; finger = e.pointerId; OnDrag(e);
    }
    public void OnDrag(PointerEventData e)
    {
        if (e.pointerId != finger) return;
        if (kind == Kind.Look) look += e.delta * (1080f / Screen.height);
        if (kind != Kind.Joystick) return;
        var rt = (RectTransform)transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var p);
        float r = rt.rect.width * 0.5f;
        Value = Vector2.ClampMagnitude(p / r, 1f);
        if (knob) knob.anchoredPosition = Value * r;
    }
    public void OnPointerUp(PointerEventData e) { if (e.pointerId == finger) Release(); }
    void OnDisable() { Release(); }
    void Release()
    {
        Held = false; finger = int.MinValue; Value = Vector2.zero;
        if (knob) knob.anchoredPosition = Vector2.zero;
    }
}
