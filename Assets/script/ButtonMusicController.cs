using UnityEngine;
using UnityEngine.UI;

public class ButtonMusicController : MonoBehaviour
{
    public AudioSource mainMenuMusic; // Musik untuk MainMenu
    public Button muteButton; // Tombol Start (ButtonStart)

    void Start()
    {
        if (muteButton != null)
        {
            muteButton.onClick.AddListener(ChangeMusic); // Tambahkan listener ke tombol
        }
      
        if (mainMenuMusic != null)
        {
            mainMenuMusic.Play(); // Mainkan musik MainMenu
        }
    }

    private void ChangeMusic()
    {
        // Hentikan musik MainMenu
        if (mainMenuMusic != null && mainMenuMusic.isPlaying)
        {
            mainMenuMusic.Stop();
        }
    }
}
