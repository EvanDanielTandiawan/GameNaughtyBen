using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickItem : MonoBehaviour
{
    public GameObject riffleOnPlayer; // Model rifle di pemain
    public GameObject pistolOnPlayer; // Model pistol di pemain
    public GameObject bombOnPlayer; // Model bomb di pemain

    public GameObject riffleObject; // Objek rifle di dunia
    public GameObject pistolObject; // Objek pistol di dunia
    public GameObject bombObject; // Objek bomb di dunia

    private string currentWeapon = ""; // Status senjata yang sedang dipegang (Riffle, Pistol, atau Bomb)
    private tembak shootingScript; // Referensi ke script tembak

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player"); // Cari GameObject dengan tag "Player"
        if (player != null)
        {
            shootingScript = player.GetComponent<tembak>(); // Ambil script tembak dari pemain
            if (shootingScript == null)
            {
                Debug.LogError("Skrip tembak tidak ditemukan pada GameObject pemain!");
            }
            else
            {
                shootingScript.SetHasGun(false); // Nonaktifkan kemampuan menembak di awal
            }
        }
        else
        {
            Debug.LogError("GameObject dengan tag 'Player' tidak ditemukan!");
        }

        riffleOnPlayer.SetActive(false);
        pistolOnPlayer.SetActive(false);
        bombOnPlayer.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (Input.GetKey(KeyCode.E))
            {
                // Jika pemain dekat dengan rifle
                if (this.gameObject == riffleObject)
                {
                    PickRiffle();
                }
                // Jika pemain dekat dengan pistol
                else if (this.gameObject == pistolObject)
                {
                    PickPistol();
                }
                // Jika pemain dekat dengan bomb
                else if (this.gameObject == bombObject)
                {
                    PickBomb();
                }
            }
            else if (Input.GetKey(KeyCode.F))
            {
                DropCurrentWeapon(); // Drop senjata ke dunia
            }
        }
    }

    private void PickRiffle()
    {
        DropCurrentWeapon(); // Drop senjata yang sedang dipegang
        currentWeapon = "Riffle";
        riffleObject.SetActive(false); // Hilangkan rifle dari dunia
        riffleOnPlayer.SetActive(true); // Tampilkan rifle di pemain
        pistolOnPlayer.SetActive(false);
        bombOnPlayer.SetActive(false);

        // Aktifkan kemampuan menembak
        if (shootingScript != null)
        {
            shootingScript.SetHasGun(true);
            Debug.Log("Player sekarang memegang rifle.");
        }
    }

    private void PickPistol()
    {
        DropCurrentWeapon(); // Drop senjata yang sedang dipegang
        currentWeapon = "Pistol";
        pistolObject.SetActive(false); // Hilangkan pistol dari dunia
        pistolOnPlayer.SetActive(true); // Tampilkan pistol di pemain
        riffleOnPlayer.SetActive(false);
        bombOnPlayer.SetActive(false);

        // Aktifkan kemampuan menembak
        if (shootingScript != null)
        {
            shootingScript.SetHasGun(true);
            Debug.Log("Player sekarang memegang pistol.");
        }
    }

    private void PickBomb()
    {
        DropCurrentWeapon(); // Drop senjata yang sedang dipegang
        currentWeapon = "Bomb";
        bombObject.SetActive(false); // Hilangkan bomb dari dunia
        bombOnPlayer.SetActive(true); // Tampilkan bomb di pemain
        riffleOnPlayer.SetActive(false);
        pistolOnPlayer.SetActive(false);

        // Aktifkan kemampuan menembak
        if (shootingScript != null)
        {
            shootingScript.SetHasGun(true);
            Debug.Log("Player sekarang memegang bomb.");
        }
    }

    private void DropCurrentWeapon()
    {
        // Drop rifle ke dunia jika sedang dipegang
        if (currentWeapon == "Riffle")
        {
            riffleObject.GetComponent<MeshRenderer>().enabled = true;
            riffleObject.SetActive(true); // Tampilkan rifle di dunia
            riffleOnPlayer.SetActive(false); // Hilangkan rifle dari pemain
        }
        // Drop pistol ke dunia jika sedang dipegang
        else if (currentWeapon == "Pistol")
        {
            pistolObject.SetActive(true); // Tampilkan pistol di dunia
            pistolOnPlayer.SetActive(false); // Hilangkan pistol dari pemain
        }
        // Drop bomb ke dunia jika sedang dipegang
        else if (currentWeapon == "Bomb")
        {
            bombObject.SetActive(true); // Tampilkan bomb di dunia
            bombOnPlayer.SetActive(false); // Hilangkan bomb dari pemain
        }

        currentWeapon = ""; // Reset status senjata
        if (shootingScript != null)
        {
            shootingScript.SetHasGun(false); // Nonaktifkan kemampuan menembak
        }
    }
}
