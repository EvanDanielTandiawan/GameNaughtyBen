using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playerController : MonoBehaviour
{
    public Animator playerAnim;
    public Rigidbody playerRigid;
    public float w_speed, wb_speed, olw_speed, rn_speed, ro_speed;
    public bool walking;
    public Transform playerTrans;
    // ini yg diatas masih yang sebelumnya
    public ParticleSystem dust;

    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float rotationSpeed = 500f;

    Quaternion targetRotation;

    Animator animator;

    camera cameraController;

    CharacterController characterController;

    private StaminaManager staminaManager; //referensi ke script StaminaManager1

    private Vector3 gravity = Vector3.zero; //menyimpan nilai gravitasi
    [SerializeField] float gravityScale = 9.81f; //kekuatan gravitasi
    [SerializeField] LayerMask groundLayer; //layer untuk mendeteksi tanah
    [SerializeField] float groundCheckDistance = 0.1f; //jarak untuk memeriksa tanah

    private bool isGrounded; //status apakah player berada di tanah

    private void Start()
    {
        LockCursor();
    }

    private void Awake()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        cameraController = Camera.main.GetComponent<camera>();
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        if (currentScene == "Level2")
        {
            staminaManager = FindObjectOfType<StaminaManager>(); //cari StaminaManager1 buat Level2
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleAnimation();
        
        if (Input.GetMouseButtonDown(0))
        {
            UnlockCursor();
        }

    }

    private void HandleMovement()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float moveAmount = Mathf.Abs(h) + Mathf.Abs(v);

        var moveInput = (new Vector3(h, 0, v)).normalized;
        var moveDir = cameraController.PlanarRotation * moveInput;

        isGrounded = CheckGrounded(); //periksa apakah pemain di tanah

        if (!isGrounded) //terapkan gravitasi
        {
            gravity += Vector3.down * gravityScale * Time.deltaTime;
        }
        else
        {
            gravity = Vector3.zero; //reset gravitasi saat di tanah
        }

        if (moveAmount > 0) //gerakan player
        {
            characterController.Move((moveDir * moveSpeed + gravity) * Time.deltaTime);
            targetRotation = Quaternion.LookRotation(moveDir);

            if (currentScene == "Level2")
            {
                staminaManager.PlayerMovement(true); //beritau staminaManager bahwa player gerak
            }
        }
        else if (moveAmount <= 0 && currentScene == "Level2")
        {
            staminaManager.PlayerMovement(false); //beritau staminaManager bahwa player tidak bergerak
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    private void HandleAnimation()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            playerAnim.SetTrigger("jog");
            playerAnim.ResetTrigger("idle");


            //steps1.SetActive(true);
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            playerAnim.ResetTrigger("jog");
            playerAnim.SetTrigger("idle");

            //steps1.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            playerAnim.SetTrigger("jog backward");
            playerAnim.ResetTrigger("idle");
            //steps1.SetActive(true);
        }
        if (Input.GetKeyUp(KeyCode.S))
        {
            playerAnim.ResetTrigger("jog backward");
            playerAnim.SetTrigger("idle");
            //steps1.SetActive(false);
        }
        if (Input.GetMouseButtonDown(0)) // 0 adalah tombol kiri mouse
        {
            playerAnim.SetTrigger("throw");
            playerAnim.ResetTrigger("idle");

            // Tambahkan logika melempar objek di sini, jika diperlukan.
        }

        if (Input.GetKeyDown(KeyCode.Space)) // 0 adalah tombol kiri mouse
        {
            playerAnim.ResetTrigger("idle");
            playerAnim.SetTrigger("jumping");
            // Tambahkan logika melempar objek di sini, jika diperlukan.
        }

        if (Input.GetKey(KeyCode.A))
        {
            // playerAnim.SetTrigger("jog");
            playerTrans.Rotate(0, -ro_speed * Time.deltaTime, 0);
            //  playerAnim.ResetTrigger("idle");
        }
        if (Input.GetKey(KeyCode.D))
        {
            playerAnim.SetTrigger("jog");
            playerTrans.Rotate(0, ro_speed * Time.deltaTime, 0);
            playerAnim.ResetTrigger("idle");
        }
    }

    private bool CheckGrounded()
    {
        //gunakan raycast untuk memeriksa apakah pemain berada di tanah
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
