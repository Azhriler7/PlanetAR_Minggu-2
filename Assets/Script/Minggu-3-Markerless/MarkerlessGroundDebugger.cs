using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Vuforia;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MarkerlessGroundDebugger : MonoBehaviour
{
    [Header("Komponen Vuforia & Objek 3D")]
    [SerializeField] private PlaneFinderBehaviour planeFinder;
    [SerializeField] private GameObject groundPlaneStage;
    [SerializeField] private GameObject targetObject;
    [SerializeField] private ARObjectManipulator objectManipulator;

    [Header("UI Kotak Pemberitahuan & Reset")]
    [SerializeField] private UnityEngine.UI.Image notificationBoxImage;
    [SerializeField] private UnityEngine.UI.Text debugStatusText;
    [SerializeField] private UnityEngine.UI.Button resetButton;
    [SerializeField] private Color scanningColor = new Color(0.9f, 0.7f, 0.1f, 0.9f);
    [SerializeField] private Color detectedColor = new Color(0.15f, 0.75f, 0.3f, 0.9f);

    [Header("Pengaturan Cadangan Tanpa ARCore")]
    [SerializeField] private bool allowTapFallback = true;
    [SerializeField] private float fallbackDistance = 1.5f;
    [SerializeField] private float fallbackHeightOffset = 0.45f;

    private float lastHitTime = -10f;
    private bool isPlaced = false;
    private const float HitTimeout = 0.5f;

    // Inisialisasi komponen AR dan listener UI
    private void Start()
    {
        if (notificationBoxImage != null)
            notificationBoxImage.gameObject.SetActive(true);

        if (targetObject == null || groundPlaneStage == null)
        {
            UpdateStatus("Target Object atau Ground Plane Stage belum diisi di Inspector.");
            return;
        }

        groundPlaneStage.SetActive(true);
        targetObject.SetActive(false);

        VuforiaApplication.Instance.OnVuforiaStarted += HandleVuforiaStarted;

        if (planeFinder != null)
        {
            planeFinder.OnAutomaticHitTest.AddListener(HandleAutomaticHitTest);
            planeFinder.OnInteractiveHitTest.AddListener(HandleInteractiveHitTest);
        }

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetScan);

        UpdateStatus("Menyiapkan kamera AR...");
    }

    // Hapus listener saat objek dihancurkan
    private void OnDestroy()
    {
        if (VuforiaApplication.Instance != null)
            VuforiaApplication.Instance.OnVuforiaStarted -= HandleVuforiaStarted;

        if (planeFinder != null)
        {
            planeFinder.OnAutomaticHitTest.RemoveListener(HandleAutomaticHitTest);
            planeFinder.OnInteractiveHitTest.RemoveListener(HandleInteractiveHitTest);
        }

        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetScan);
    }

    // Aktifkan autofokus kamera kontinu
    private void HandleVuforiaStarted()
    {
        if (VuforiaBehaviour.Instance != null)
            VuforiaBehaviour.Instance.CameraDevice.SetFocusMode(FocusMode.FOCUS_MODE_CONTINUOUSAUTO);
    }

    // Perbarui status pemindaian lantai dan deteksi ketukan layar
    private void Update()
    {
        if (isPlaced || targetObject == null || groundPlaneStage == null) return;

        if (!VuforiaApplication.Instance.IsInitialized || VuforiaBehaviour.Instance == null)
        {
            UpdateStatus("Menyiapkan kamera AR...");
            return;
        }

        bool isGroundDetected = (Time.time - lastHitTime) <= HitTimeout;

        if (isGroundDetected)
        {
            if (notificationBoxImage != null)
                notificationBoxImage.color = detectedColor;

            UpdateStatus("Lantai terdeteksi! Ketuk layar untuk memunculkan objek.");
        }
        else
        {
            if (notificationBoxImage != null)
                notificationBoxImage.color = scanningColor;

            if (allowTapFallback)
                UpdateStatus("Arahkan kamera ke lantai atau ketuk layar untuk memunculkan objek.");
            else
                UpdateStatus("Arahkan kamera ke permukaan lantai atau meja bertekstur.");

            if (allowTapFallback && IsScreenTapped() && !IsPointerOverUI())
                PlaceObjectInFrontOfCamera();
        }
    }

    // Catat waktu permukaan terdeteksi otomatis
    private void HandleAutomaticHitTest(HitTestResult result)
    {
        lastHitTime = Time.time;
    }

    // Munculkan objek saat lantai terdeteksi dan layar diketuk
    private void HandleInteractiveHitTest(HitTestResult result)
    {
        isPlaced = true;
        ShowTargetObjectWithRenderers();

        if (notificationBoxImage != null)
            notificationBoxImage.gameObject.SetActive(false);
    }

    // Tempatkan objek di depan kamera jika tanpa ARCore
    private void PlaceObjectInFrontOfCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        var observerHandler = groundPlaneStage.GetComponent<DefaultObserverEventHandler>();
        if (observerHandler != null)
            observerHandler.enabled = false;

        Vector3 forwardFlat = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
        if (forwardFlat.sqrMagnitude < 0.01f)
            forwardFlat = cam.transform.forward;

        Vector3 spawnPosition = cam.transform.position + (forwardFlat * fallbackDistance) + (Vector3.down * fallbackHeightOffset);
        groundPlaneStage.transform.position = spawnPosition;
        groundPlaneStage.transform.rotation = Quaternion.LookRotation(-forwardFlat, Vector3.up);

        isPlaced = true;
        ShowTargetObjectWithRenderers();

        if (notificationBoxImage != null)
            notificationBoxImage.gameObject.SetActive(false);
    }

    // Aktifkan objek beserta seluruh Renderer dan Collider anaknya
    private void ShowTargetObjectWithRenderers()
    {
        targetObject.SetActive(true);

        Renderer[] renderers = targetObject.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
            r.enabled = true;

        Collider[] colliders = targetObject.GetComponentsInChildren<Collider>(true);
        foreach (Collider c in colliders)
            c.enabled = true;
    }

    // Deteksi ketukan layar sentuh atau klik mouse
    private bool IsScreenTapped()
    {
#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;
        return false;
#else
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            return true;
        return Input.GetMouseButtonDown(0);
#endif
    }

    // Cek apakah sentuhan mengenai elemen UI
    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
        return EventSystem.current.IsPointerOverGameObject();
#else
        if (Input.touchCount > 0)
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        return EventSystem.current.IsPointerOverGameObject();
#endif
    }

    // Reset pemindaian dan sembunyikan kembali objek 3D
    public void ResetScan()
    {
        isPlaced = false;
        lastHitTime = -10f;

        var observerHandler = groundPlaneStage.GetComponent<DefaultObserverEventHandler>();
        if (observerHandler != null)
            observerHandler.enabled = true;

        if (objectManipulator != null)
            objectManipulator.ResetTransform();

        if (targetObject != null)
            targetObject.SetActive(false);

        if (notificationBoxImage != null)
        {
            notificationBoxImage.gameObject.SetActive(true);
            notificationBoxImage.color = scanningColor;
        }

        UpdateStatus("Arahkan kamera ke lantai atau ketuk layar untuk memunculkan objek.");
    }

    // Perbarui teks pemberitahuan di layar
    private void UpdateStatus(string message)
    {
        if (debugStatusText != null)
            debugStatusText.text = message;
    }
}