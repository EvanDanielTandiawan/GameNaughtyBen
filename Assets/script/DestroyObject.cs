using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DestroyObject : MonoBehaviour
{
    public GameObject obj; //peluru
    public GameObject particle_obj; //partikel efek berupa kunci
    public int health = 3;
    public Image healthBar; //referensi ke healthBar UI
    private float fillAmount; //nilai fill untuk healthBar

    // Start is called before the first frame update
    void Start()
    {
        if (healthBar == null)
        {
            Debug.LogError("Health Bar is not assigned");
        }
        fillAmount = 1f; //set fill awal healthBaru ke penuh
        //  animator.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.fillAmount = (float)health/3f;
    }


    void OnCollisionEnter(Collision other)
    {

        if (other.gameObject.tag == "peluru") //jika object terkena peluru tembakan
        {
            Destroy(other.gameObject); //peluru hilang

            health--; //health object akan berkurang
            if (health <= 0)
            {
                Destroy(gameObject); //object hancur saat health habis
                //muncul kunci setelah object hancur
                Instantiate(obj, gameObject.transform.position, Quaternion.identity);

                //munculkan partikel efek
                var pp = Instantiate(particle_obj, gameObject.transform.position + Vector3.up * 1.0f, Quaternion.identity) as GameObject;
                pp.gameObject.SetActive(true);
                if (obj != null)
                {
                    GameObject keyInstance = Instantiate(obj, gameObject.transform.position, Quaternion.identity);
                    Destroy(keyInstance, 3f); // Hancurkan kunci setelah 3 detik
                }


            }

            //audio.PlayOneShot(hitSound);
        }

    }
}