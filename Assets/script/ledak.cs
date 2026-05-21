using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ledak : MonoBehaviour
{
    public float force = 30f; // Gaya peluru
    public Transform pucuk; // Posisi awal peluru
    public GameObject peluru; // Prefab peluru
    public AudioClip suara; // Suara tembakan
    public float explosionForce = 1000f;
    private AudioSource audioSource; // Komponen audio source

    private bool hasGun = false; // Apakah player memegang senjata

    void Start()
    {
        // Pastikan AudioSource terpasang
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource tidak ditemukan! Tambahkan komponen AudioSource ke GameObject ini.");
        }

        SetHasGun(false); // Pastikan status awal tidak bisa menembak
        Debug.Log("Script tembak siap.");
    }

    public void SetHasGun(bool status)
    {
        hasGun = status;
        Debug.Log(hasGun ? "Player memegang senjata." : "Player tidak memegang senjata.");
    }

    void Update()
    {
        // Jika player tidak memegang senjata, hentikan eksekusi
        if (!hasGun)
        {
            return;
        }

        // Cek input untuk menembak
        if (Input.GetMouseButtonDown(0)) // Tombol kiri mouse
        {
            Debug.Log("Menembak...");
            TembakPeluru();
        }
    }

    private void TembakPeluru()
    {
        // Pastikan prefab peluru dan posisi pucuk sudah diassign
        if (pucuk == null)
        {
            Debug.LogError("Pucuk belum diassign! Harap assign Transform pucuk di Inspector.");
            return;
        }
        if (peluru == null)
        {
            Debug.LogError("Prefab peluru belum diassign! Harap assign prefab peluru di Inspector.");
            return;
        }

        // Spawn peluru di posisi pucuk
        GameObject spawnedPeluru = Instantiate(peluru, pucuk.position, pucuk.rotation);
        Debug.Log("Peluru ditembakkan!");

        // Berikan gaya pada peluru
        Rigidbody rb = spawnedPeluru.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddExplosionForce(300f, rb.worldCenterOfMass, 100f);
        }
        else
        {
            Debug.LogError("Rigidbody tidak ditemukan pada prefab peluru!");
        }

        // Mainkan suara tembakan
        if (suara != null && audioSource != null)
        {
            audioSource.PlayOneShot(suara);
        }

        // Hancurkan peluru setelah beberapa detik
        Destroy(spawnedPeluru, 3f);
    }
}

