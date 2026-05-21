using UnityEngine;

public class pickriffle : MonoBehaviour
{
    public GameObject riffleOnPlayer; // Model rifle di pemain
    public tembak shootingScript; // Referensi ke script tembak
    private bool isPickedUp = false; // Status apakah rifle sudah diambil

    // Variabel global untuk memastikan hanya satu senjata yang bisa diambil
    public static bool isAnyGunPickedUp = false;

    void Start()
    {
        riffleOnPlayer.SetActive(false); // Sembunyikan rifle di pemain saat mulai
    }

    private void OnTriggerStay(Collider other)
    {
        // Pastikan hanya pemain yang dapat berinteraksi
        if (other.gameObject.tag == "Player")
        {
            // Jika tombol E ditekan dan belum ada senjata lain yang diambil
            if (Input.GetKey(KeyCode.E) && !isPickedUp && !isAnyGunPickedUp)
            {
                isPickedUp = true; // Tandai bahwa rifle telah diambil
                isAnyGunPickedUp = true; // Tandai bahwa ada senjata yang diambil
                this.GetComponent<MeshRenderer>().enabled = false; // Sembunyikan model rifle
                riffleOnPlayer.SetActive(true); // Tampilkan rifle di pemain
                
                Debug.Log("Rifle diambil. Player sekarang memegang rifle.");
            }
            // Jika tombol F ditekan dan rifle sedang dipegang
            else if (Input.GetKey(KeyCode.F) && isPickedUp)
            {
                isPickedUp = false; // Tandai bahwa rifle telah dikembalikan
                isAnyGunPickedUp = false; // Tandai bahwa tidak ada senjata yang dipegang
                this.GetComponent<MeshRenderer>().enabled = true; // Tampilkan model rifle
                riffleOnPlayer.SetActive(false); // Sembunyikan rifle di pemain
               
                Debug.Log("Rifle dikembalikan. Player tidak memegang senjata.");
            }
        }
    }
}
