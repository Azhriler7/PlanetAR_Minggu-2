using UnityEngine;
using UnityEngine.UI;
using Vuforia;

public class MarkerlessGroundDebugger : MonoBehaviour
{
    [Header("Komponen Vuforia Ground Plane")]
    [SerializeField] private PlaneFinderBehaviour planeFinder;
    [SerializeField] private GameObject groundPlaneStage;
    [SerializeField] private ARObjectManipulator objectManipulator;

    [Header("UI Kotak Pemberitahuan & Reset")]
    [SerializeField] private UnityEngine.UI.Image notificationBoxImage;
    [SerializeField] private UnityEngine.UI.Text debugStatusText;
    [SerializeField] private UnityEngine.UI.Button resetButton;
    [SerializeField] private Color scanningColor = new Color(0.9f, 0.7f, 0.1f, 0.85f);
    [SerializeField] private Color detectedColor = new Color(0.15f, 0.75f, 0.3f, 0.85f);

    private float lastHitTime = -10f;
    private bool isPlaced = false;
    private const float HitTimeout = 0.4f;

    // Menginisialisasi event Vuforia, Plane Finder, dan tombol Reset
    private void Start()
    {
        VuforiaApplication.Instance.OnVuforiaStarted += HandleVuforiaStarted;

        if (planeFinder != null)
        {
            planeFinder.OnAutomaticHitTest.AddListener(HandleAutomaticHitTest);
            planeFinder.OnInteractiveHitTest.AddListener(HandleInteractiveHitTest);
        }

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetScan);

        if (notificationBoxImage != null)
            notificationBoxImage.gameObject.SetActive(true);

        UpdateStatus("Menginisialisasi kamera AR...");
    }

    // Membersihkan listener saat objek dihancurkan
    private void OnDestroy()
    {
        VuforiaApplication.Instance.OnVuforiaStarted -= HandleVuforiaStarted;

        if (planeFinder != null)
        {
            planeFinder.OnAutomaticHitTest.RemoveListener(HandleAutomaticHitTest);
            planeFinder.OnInteractiveHitTest.RemoveListener(HandleInteractiveHitTest);
        }

        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetScan);
    }

    // Mengaktifkan autofokus kamera kontinu
    private void HandleVuforiaStarted()
    {
        VuforiaBehaviour.Instance.CameraDevice.SetFocusMode(FocusMode.FOCUS_MODE_CONTINUOUSAUTO);
    }

    // Memperbarui warna kotak dan teks status sebelum objek ditempatkan
    private void Update()
    {
        if (isPlaced) return;

        if (!VuforiaApplication.Instance.IsInitialized)
        {
            UpdateStatus("Menunggu Vuforia Engine aktif...");
            return;
        }

        bool isGroundDetected = (Time.time - lastHitTime) <= HitTimeout;

        if (isGroundDetected)
        {
            if (notificationBoxImage != null)
                notificationBoxImage.color = detectedColor;

            UpdateStatus("Permukaan terdeteksi! Ketuk layar untuk memunculkan objek.");
        }
        else
        {
            if (notificationBoxImage != null)
                notificationBoxImage.color = scanningColor;

            UpdateStatus("Ground belum terdeteksi.\nInfo: " + GetDeviceTrackingDiagnostic());
        }
    }

    // Mengambil penyebab teknis dari Device Pose Tracker Vuforia
    private string GetDeviceTrackingDiagnostic()
    {
        var devicePose = VuforiaBehaviour.Instance.DevicePoseBehaviour;
        if (devicePose == null)
            return "DevicePoseBehaviour tidak aktif.";

        TargetStatus status = devicePose.TargetStatus;

        switch (status.StatusInfo)
        {
            case StatusInfo.INITIALIZING:
                return "Kalibrasi sensor. Gerakkan HP perlahan ke kiri/kanan.";
            case StatusInfo.INSUFFICIENT_FEATURES:
                return "Permukaan terlalu polos. Arahkan ke lantai/meja bertekstur.";
            case StatusInfo.INSUFFICIENT_LIGHT:
                return "Cahaya ruangan terlalu gelap. Tambah pencahayaan.";
            case StatusInfo.EXCESSIVE_MOTION:
                return "Gerakan HP terlalu cepat. Perlambat gerakan kamera.";
            case StatusInfo.RELOCALIZING:
                return "Mencoba mengenali ulang posisi ruangan...";
            default:
                return "Status Pose: " + status.Status + " (" + status.StatusInfo + ")";
        }
    }

    // Mencatat waktu permukaan terdeteksi otomatis
    private void HandleAutomaticHitTest(HitTestResult result)
    {
        lastHitTime = Time.time;
    }

    // Menyembunyikan kotak notifikasi setelah objek berhasil ditempatkan
    private void HandleInteractiveHitTest(HitTestResult result)
    {
        isPlaced = true;

        if (notificationBoxImage != null)
            notificationBoxImage.gameObject.SetActive(false);
    }

    // Mengulang proses pemindaian lantai dan menyembunyikan objek 3D
    public void ResetScan()
    {
        isPlaced = false;
        lastHitTime = -10f;

        if (objectManipulator != null)
            objectManipulator.ResetTransform();

        if (groundPlaneStage != null)
            groundPlaneStage.SetActive(false);

        var devicePose = VuforiaBehaviour.Instance.DevicePoseBehaviour;
        if (devicePose != null)
            devicePose.Reset();

        if (notificationBoxImage != null)
        {
            notificationBoxImage.gameObject.SetActive(true);
            notificationBoxImage.color = scanningColor;
        }

        UpdateStatus("Scan direset. Arahkan kamera ke permukaan bertekstur.");
    }

    // Memperbarui isi teks pemberitahuan
    private void UpdateStatus(string message)
    {
        if (debugStatusText != null)
            debugStatusText.text = message;
    }
}