using UnityEngine;
using UnityEngine.Video;

public class VideoScript : MonoBehaviour
{
    public VideoPlayer _video;

    public void btn_sentuh(int id)
    {
        if (id == 0)
        {
            _video.Stop();
        }
        else if (id == 1)
        {
            _video.Play();
        }
        else if (id == 2)
        {
            _video.Pause();
        }
    }
}