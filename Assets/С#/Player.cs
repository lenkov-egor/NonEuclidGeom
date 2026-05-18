using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float mouse_sens;
    public float speed;

    public GameObject cam;
    public Rigidbody rb;

    public LayerMask ground_mask;

    Vector2 cam_rotation;
    Vector3 move_dir;
    bool in_ground;

    public Text mouse_text;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        mouse_text.text = "" + mouse_sens;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            mouse_sens += 50;
            mouse_text.text = "" + mouse_sens;
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            mouse_sens -= 50;
            mouse_text.text = "" + mouse_sens;
        }

        //Мышь
        cam_rotation += new Vector2(-Input.GetAxisRaw("Mouse Y"), Input.GetAxisRaw("Mouse X")) * Time.fixedDeltaTime * mouse_sens;
        cam_rotation = new Vector2(Mathf.Clamp(cam_rotation.x, -90f, 90f), cam_rotation.y);
        transform.rotation = Quaternion.Euler(0, cam_rotation.y, 0);
        cam.transform.localRotation = Quaternion.Euler(cam_rotation.x, 0, 0);

        //Ввод передвижения
        move_dir = transform.right * Input.GetAxisRaw("Horizontal") + transform.forward * Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {

        //Передвижение
        in_ground = Physics.Raycast(transform.position, Vector3.down, 1.2f, ground_mask);
        if (in_ground)
        {
            rb.AddForce(move_dir.normalized * speed, ForceMode.Force);
            rb.drag = 5;
        }
        else rb.drag = 0;
    }
}
