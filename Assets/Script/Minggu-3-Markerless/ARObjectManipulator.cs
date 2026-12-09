using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.EnhancedTouch;
#endif

public class ARObjectManipulator : MonoBehaviour
{
    [Header("Pengaturan Zoom (Cubit 2 Jari)")]
    [SerializeField] private float minScaleMultiplier = 0.3f;
    [SerializeField] private float maxScaleMultiplier = 3.0f;

    [Header("Pengaturan Rotasi (Geser 1 Jari)")]
    [SerializeField] private bool enableRotation = true;
    [SerializeField] private float rotationSpeed = 0.4f;

    private Vector3 initialScale;
    private Quaternion initialRotation;
    private float initialPinchDistance;
    private Vector3 scaleAtPinchStart;

    // Menyimpan ukuran dan rotasi awal objek
    private void Awake()
    {
        initialScale = transform.localScale;
        initialRotation = transform.localRotation;
    }

    // Mengaktifkan dukungan sentuhan saat objek aktif
    private void OnEnable()
    {
#if ENABLE_INPUT_SYSTEM
        EnhancedTouchSupport.Enable();
#endif
    }

    // Menonaktifkan dukungan sentuhan saat objek nonaktif
    private void OnDisable()
    {
#if ENABLE_INPUT_SYSTEM
        EnhancedTouchSupport.Disable();
#endif
    }

    // Membaca gestur sentuhan layar setiap frame
    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        HandleNewInputTouch();
#else
        HandleLegacyInputTouch();
#endif
    }

#if ENABLE_INPUT_SYSTEM
    // Memproses gestur cubit dan geser menggunakan New Input System
    private void HandleNewInputTouch()
    {
        var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;

        if (touches.Count == 1 && enableRotation)
        {
            var touch = touches[0];
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                transform.Rotate(Vector3.up, -touch.delta.x * rotationSpeed, Space.Self);
            }
        }
        else if (touches.Count == 2)
        {
            var touch0 = touches[0];
            var touch1 = touches[1];

            if (touch0.phase == UnityEngine.InputSystem.TouchPhase.Began ||
                touch1.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                initialPinchDistance = Vector2.Distance(touch0.screenPosition, touch1.screenPosition);
                scaleAtPinchStart = transform.localScale;
            }
            else if (touch0.phase == UnityEngine.InputSystem.TouchPhase.Moved ||
                     touch1.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                float currentDistance = Vector2.Distance(touch0.screenPosition, touch1.screenPosition);
                if (initialPinchDistance > 0.01f)
                {
                    float factor = currentDistance / initialPinchDistance;
                    ApplyClampedScale(scaleAtPinchStart * factor);
                }
            }
        }
    }
#else
    // Memproses gestur cubit dan geser menggunakan Input Manager lama
    private void HandleLegacyInputTouch()
    {
        if (Input.touchCount == 1 && enableRotation)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                transform.Rotate(Vector3.up, -touch.deltaPosition.x * rotationSpeed, Space.Self);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            if (touch0.phase == TouchPhase.Began || touch1.phase == TouchPhase.Began)
            {
                initialPinchDistance = Vector2.Distance(touch0.position, touch1.position);
                scaleAtPinchStart = transform.localScale;
            }
            else if (touch0.phase == TouchPhase.Moved || touch1.phase == TouchPhase.Moved)
            {
                float currentDistance = Vector2.Distance(touch0.position, touch1.position);
                if (initialPinchDistance > 0.01f)
                {
                    float factor = currentDistance / initialPinchDistance;
                    ApplyClampedScale(scaleAtPinchStart * factor);
                }
            }
        }
    }
#endif

    // Membatasi skala objek agar tidak terlalu kecil atau terlalu besar
    private void ApplyClampedScale(Vector3 targetScale)
    {
        float minX = initialScale.x * minScaleMultiplier;
        float maxX = initialScale.x * maxScaleMultiplier;
        float clampedX = Mathf.Clamp(targetScale.x, minX, maxX);
        float ratio = clampedX / initialScale.x;
        transform.localScale = initialScale * ratio;
    }

    // Mengembalikan ukuran dan rotasi objek ke kondisi semula
    public void ResetTransform()
    {
        transform.localScale = initialScale;
        transform.localRotation = initialRotation;
    }
}