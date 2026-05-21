using UnityEngine;

public class pickPistol : MonoBehaviour
{
    public GameObject pistolOnPlayer; // Model pistol di pemain
    public tembak shootingScript; // Referensi ke script tembak
    private bool isPickedUp = false; // Status apakah pistol sudah diambil

    // Variabel global untuk memastikan hanya satu senjata yang bisa diambil
    public static bool isAnyGunPickedUp = false;

    void Start()
    {
        pistolOnPlayer.SetActive(false); // Sembunyikan pistol di pemain saat mulai
    }

    private void OnTriggerStay(Collider other)
    {
        // Pastikan hanya pemain yang dapat berinteraksi
        if (other.gameObject.tag == "Player")
        {
            // Jika tombol E ditekan dan belum ada senjata lain yang diambil
            if (Input.GetKey(KeyCode.E) && !isPickedUp && !isAnyGunPickedUp)
            {
                isPickedUp = true; // Tandai bahwa pistol telah diambil
                isAnyGunPickedUp = true; // Tandai bahwa ada senjata yang diambil
                this.GetComponent<MeshRenderer>().enabled = false; // Sembunyikan model pistol
                pistolOnPlayer.SetActive(true); // Tampilkan pistol di pemain
               
                Debug.Log("Pistol diambil. Player sekarang memegang pistol.");
            }
            // Jika tombol F ditekan dan pistol sedang dipegang
            else if (Input.GetKey(KeyCode.F) && isPickedUp)
            {
                isPickedUp = false; // Tandai bahwa pistol telah dikembalikan
                isAnyGunPickedUp = false; // Tandai bahwa tidak ada senjata yang dipegang
                this.GetComponent<MeshRenderer>().enabled = true; // Tampilkan model pistol
                pistolOnPlayer.SetActive(false); // Sembunyikan pistol di pemain
                
                Debug.Log("Pistol dikembalikan. Player tidak memegang senjata.");
            }
        }
    }
}
