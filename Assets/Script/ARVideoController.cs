using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using Vuforia;

public class ARVideoController : MonoBehaviour
{
    [Header("Komponen AR & Video")]
    [SerializeField] private ObserverBehaviour imageTarget;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject videoPlane;

    [Header("Kontrol UI")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button stopButton;
    [SerializeField] private TMP_Text statusText;

    private bool isTargetTracked = false;

    // Fungsi inisialisasi event target, video, dan tombol UI
    private void Start()
    {
        if (videoPlane != null)
            videoPlane.SetActive(false);

        if (imageTarget != null)
            imageTarget.OnTargetStatusChanged += HandleTargetStatusChanged;

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.errorReceived += HandleVideoError;
            videoPlayer.prepareCompleted += HandleVideoPrepared;
        }

        if (playButton != null) playButton.onClick.AddListener(PlayVideo);
        if (pauseButton != null) pauseButton.onClick.AddListener(PauseVideo);
        if (stopButton != null) stopButton.onClick.AddListener(StopVideo);

        UpdateStatusText("Arahkan kamera ke gambar marker...");
    }

    // Fungsi membersihkan listener saat objek dihancurkan
    private void OnDestroy()
    {
        if (imageTarget != null)
            imageTarget.OnTargetStatusChanged -= HandleTargetStatusChanged;

        if (videoPlayer != null)
        {
            videoPlayer.errorReceived -= HandleVideoError;
            videoPlayer.prepareCompleted -= HandleVideoPrepared;
        }
    }

    // Fungsi merespons perubahan deteksi marker Vuforia
    private void HandleTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        isTargetTracked = status.Status == Status.TRACKED ||
                          status.Status == Status.EXTENDED_TRACKED;

        if (isTargetTracked)
        {
            if (videoPlane != null) videoPlane.SetActive(true);
            UpdateStatusText("Marker terdeteksi. Menyiapkan video...");
            PlayVideo();
        }
        else
        {
            if (videoPlayer != null && videoPlayer.isPlaying)
                videoPlayer.Pause();

            if (videoPlane != null) videoPlane.SetActive(false);
            UpdateStatusText("Marker hilang. Arahkan kembali kamera ke marker.");
        }
    }

    // Fungsi memulai atau melanjutkan pemutaran video
    public void PlayVideo()
    {
        if (videoPlayer == null) return;

        if (!isTargetTracked)
        {
            UpdateStatusText("Arahkan kamera ke marker terlebih dahulu.");
            return;
        }

        if (videoPlane != null) videoPlane.SetActive(true);

        if (!videoPlayer.isPrepared)
        {
            UpdateStatusText("Memuat video...");
            videoPlayer.Prepare();
        }
        else
        {
            videoPlayer.Play();
            UpdateStatusText("Status: Video diputar");
        }
    }

    // Fungsi memulai pemutaran otomatis setelah video selesai disiapkan
    private void HandleVideoPrepared(VideoPlayer vp)
    {
        if (isTargetTracked)
        {
            vp.Play();
            UpdateStatusText("Status: Video diputar");
        }
    }

    // Fungsi menjeda pemutaran video
    public void PauseVideo()
    {
        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
            UpdateStatusText("Status: Video dijeda");
        }
    }

    // Fungsi menghentikan pemutaran video dan mengembalikan ke awal
    public void StopVideo()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            UpdateStatusText("Status: Video dihentikan");
        }
    }

    // Fungsi menampilkan pesan jika terjadi kegagalan codec/file video di HP
    private void HandleVideoError(VideoPlayer vp, string message)
    {
        UpdateStatusText("Error Video: " + message);
    }

    // Fungsi memperbarui teks pemberitahuan di layar
    private void UpdateStatusText(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}