using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerLaneMover : MonoBehaviour
{
    [Header("レーンX座標（左・中・右の順）")]
    public float[] laneX = new float[] { -2.5f, 0f, 2.5f };

    [Header("開始レーン（0=左, 1=中, 2=右）")]
    public int currentLane = 1;

    [Header("移動スピード")]
    public float moveSpeed = 12f;

    [Header("入力設定")]
    [Tooltip("ON=タップした場所に最も近いレーンへスナップ\nOFF=左半分タップで左/右半分タップで右へ1シフト")]
    public bool clickSnapToNearestLane = true;

    [Tooltip("明示的に指定しなければ Camera.main を使用")]
    public Camera cam;

    Rigidbody rb;
    private System.Collections.Generic.HashSet<int> _processedFingerIds = new System.Collections.Generic.HashSet<int>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (laneX != null && laneX.Length > 0)
        {
            currentLane = Mathf.Clamp(currentLane, 0, laneX.Length - 1);
            var p = transform.position;
            p.x = laneX[currentLane];
            transform.position = p;
        }
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame  || kb.aKey.wasPressedThisFrame) Shift(-1);
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) Shift(+1);
        }
        var gp = Gamepad.current;
        if (gp != null)
        {
            if (gp.dpad.left.wasPressedThisFrame  || gp.leftStick.left.wasPressedThisFrame)  Shift(-1);
            if (gp.dpad.right.wasPressedThisFrame || gp.leftStick.right.wasPressedThisFrame) Shift(+1);
        }
#else
        if (Input.GetKeyDown(KeyCode.LeftArrow)  || Input.GetKeyDown(KeyCode.A)) Shift(-1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) Shift(+1);
#endif

        if (TryGetPointerDown(out Vector2 screenPos))
        {
            if (!PointerIsOverUI())
            {
                if (clickSnapToNearestLane) SnapToNearestLane(screenPos);
                else HalfScreenShift(screenPos);
            }
        }

        float targetX = laneX[Mathf.Clamp(currentLane, 0, laneX.Length - 1)];
        Vector3 pos = transform.position;
        Vector3 newPos = new Vector3(targetX, pos.y, pos.z);

        if (rb && rb.isKinematic) rb.MovePosition(newPos);
        else                      transform.position = newPos;
    }

    void Shift(int dir)
    {
        currentLane = Mathf.Clamp(currentLane + dir, 0, laneX.Length - 1);
    }

    void HalfScreenShift(Vector2 screenPos)
    {
        float mid = Screen.width * 0.5f;
        if (screenPos.x < mid) Shift(-1);
        else                   Shift(+1);
        LaneTapIndicator.Instance?.Flash(currentLane);
    }

    void SnapToNearestLane(Vector2 screenPos)
    {
        var c = cam ? cam : Camera.main;
        if (c == null) { HalfScreenShift(screenPos); return; }

        var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
#if ENABLE_INPUT_SYSTEM
        Vector3 wp;
        {
            var ray = c.ScreenPointToRay(screenPos);
            if (!plane.Raycast(ray, out float enter)) return;
            wp = ray.GetPoint(enter);
        }
#else
        var ray = c.ScreenPointToRay(screenPos);
        if (!plane.Raycast(ray, out float enter)) return;
        Vector3 wp = ray.GetPoint(enter);
#endif
        float clickX = wp.x;

        int best = 0;
        float bestDist = float.PositiveInfinity;
        for (int i = 0; i < laneX.Length; i++)
        {
            float d = Mathf.Abs(laneX[i] - clickX);
            if (d < bestDist) { bestDist = d; best = i; }
        }
        currentLane = best;
        LaneTapIndicator.Instance?.Flash(currentLane);
    }

bool TryGetPointerDown(out Vector2 screenPos)
    {
#if ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            screenPos = mouse.position.ReadValue();
            return true;
        }
        var ts = Touchscreen.current;
        if (ts != null)
        {
            foreach (var touch in ts.touches)
            {
                if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    screenPos = touch.position.ReadValue();
                    return true;
                }
            }
        }
        screenPos = default;
        return false;
#else
        if (Input.GetMouseButtonDown(0))
        {
            screenPos = Input.mousePosition;
            return true;
        }
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Began)
            {
                screenPos = t.position;
                return true;
            }
        }
        screenPos = default;
        return false;
#endif
    }

    bool PointerIsOverUI()
    {
        if (EventSystem.current == null) return false;
        return false;
    }
}
