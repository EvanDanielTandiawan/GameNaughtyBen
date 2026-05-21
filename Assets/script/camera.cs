using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera : MonoBehaviour
{
    [SerializeField] Transform followTarget;

    [SerializeField] float rotationSpeed = 2f;
    [SerializeField] float distance = 5;

    [SerializeField] float minVerticalAngle = -45;
    [SerializeField] float maxVerticalAngle = 45;

    [SerializeField] Vector2 framingOffsett;

    [SerializeField] bool invertX;
    [SerializeField] bool invertY;

    float rotationX;
    float rotationY;

    float invertXVal;
    float invertYVal;

    public bool isPaused = false; //cek apakah game dipause/ngga

    void Start()
    {
        SetPaused(true);
/*        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;*/
    }

    void Update()
    {
        if (!isPaused) //jika game dijeda, abaikan pergerakan kamera
        {
            invertXVal = (invertX) ? 1 : -1;
            invertYVal = (invertY) ? -1 : 1;

            rotationX += Input.GetAxis("Mouse Y") * invertYVal * rotationSpeed;
            rotationX = Mathf.Clamp(rotationX, minVerticalAngle, maxVerticalAngle);

            rotationY += Input.GetAxis("Mouse X") * invertXVal * rotationSpeed;
        }

        var targetRotation = Quaternion.Euler(rotationX, rotationY, 0);

        var focusPosition = followTarget.position + new Vector3(framingOffsett.x, framingOffsett.y);
        
        transform.position = focusPosition - targetRotation * new Vector3(0,0, distance);
        transform.rotation = targetRotation;
    }

    public Quaternion PlanarRotation => Quaternion.Euler(0, rotationY, 0);

    public void SetPaused(bool paused)
    {
        isPaused = paused;
        if (paused)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None; //bebaskan kursor
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked; //kunci kursor kembali
        }
    }
}
