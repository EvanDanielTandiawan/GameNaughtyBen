using UnityEngine;

public class BulletController : MonoBehaviour
{
    private Rigidbody rb; // Referensi ke Rigidbody
    public float speed = 100f; // Kecepatan awal peluru
    public float velocityMagnitude = 50f; // Magnitude dari velocity peluru

    void Start()
    {
        // Ambil komponen Rigidbody dari peluru
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody tidak ditemukan pada GameObject ini!");
            return;
        }

        // Tentukan arah peluru (misalnya, arah maju objek ini)
        Vector3 bulletDirection = transform.forward;

        // Set velocity ke arah yang diinginkan
        rb.velocity = bulletDirection * velocityMagnitude;

        // Terapkan gaya dorong untuk meningkatkan kecepatan
        rb.AddForce(bulletDirection * speed, ForceMode.Acceleration);
    }
}
