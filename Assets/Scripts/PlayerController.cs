using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float smoothing = 0.2f;

    [Header("Bounds")]
    [SerializeField] private float playAreaRadius = 8f;

    private Rigidbody rb;
    private Vector3 targetPosition;
    private Vector3 velocityRef;
    private Plane groundPlane;
    private Camera mainCamera;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        targetPosition = transform.position;
        groundPlane = new Plane(Vector3.back, Vector3.zero); // плоскость XY для 2D-вида
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || !TryGetPointerPosition(out Vector2 pointerPosition))
            return;

        // Получаем позицию мыши в мировых координатах
        Ray ray = mainCamera.ScreenPointToRay(pointerPosition);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            // Ограничиваем радиусом игровой зоны
            float distFromCenter = Vector3.Distance(hitPoint, Vector3.zero);
            if (distFromCenter > playAreaRadius)
            {
                Vector3 dir = (hitPoint - Vector3.zero).normalized;
                targetPosition = dir * playAreaRadius;
            }
            else
            {
                targetPosition = hitPoint;
            }
        }
    }

    void FixedUpdate()
    {
        // Плавное движение к цели
        Vector3 newPos = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocityRef,
            smoothing,
            moveSpeed
        );

        rb.MovePosition(newPos);
    }

    private bool TryGetPointerPosition(out Vector2 pointerPosition)
    {
        if (Mouse.current != null)
        {
            pointerPosition = Mouse.current.position.ReadValue();
            return true;
        }

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            pointerPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        pointerPosition = default;
        return false;
    }

    // Визуализация игровой зоны в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Vector3.zero, playAreaRadius);
    }
}

