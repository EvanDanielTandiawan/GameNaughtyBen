using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickBaseball : MonoBehaviour
{
    public GameObject baseBallOnPlayer; // Model bola baseball di pemain
    private bool isPickedUp = false; // Status apakah bola sudah diambil
    public tembak shootingScript; // Referensi ke script tembak

    void Start()
    {
        baseBallOnPlayer.SetActive(false); // Sembunyikan bola di pemain saat mulai
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (Input.GetKey(KeyCode.E) && !isPickedUp)
            {
                isPickedUp = true;
                this.GetComponent<MeshRenderer>().enabled = false; // Sembunyikan model bola
                baseBallOnPlayer.SetActive(true); // Tampilkan bola di pemain
                
            }
            else if (Input.GetKey(KeyCode.F) && isPickedUp)
            {
                isPickedUp = false;
                this.GetComponent<MeshRenderer>().enabled = true; // Tampilkan model bola
                baseBallOnPlayer.SetActive(false); // Sembunyikan bola
                
            }
        }
    }
}
