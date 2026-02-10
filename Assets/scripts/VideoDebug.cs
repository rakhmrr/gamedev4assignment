using UnityEngine;
using UnityEngine.Video;

public class VideoDebug : MonoBehaviour
{
    private VideoPlayer vp;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();

        vp.errorReceived += (player, msg) =>
        {
            Debug.LogError("VIDEO ERROR: " + msg);
        };

        vp.prepareCompleted += (player) =>
        {
            Debug.Log("VIDEO PREPARED. Duration: " + vp.length);
            vp.Play();
        };

        vp.Prepare();
    }

    void Update()
    {
        if (vp != null)
            Debug.Log("Video time: " + vp.time);
    }
}
