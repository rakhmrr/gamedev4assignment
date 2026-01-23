using UnityEngine;
using UnityEngine.SceneManagement;

public class Boot : MonoBehaviour
{
    void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SceneManager.LoadScene("MainMenu");
    }
}
