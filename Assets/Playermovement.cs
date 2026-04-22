using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float speed;
    [SerializeField] public GameObject fireposition;
    [SerializeField] public GameObject bullet;
    
    public GameObject firetarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Debug.Log(horizontalInput);
        float verticoleInput = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector3(horizontalInput * speed, rb.linearVelocity.y, verticoleInput * speed);
        LookAtMouse();
    }
    void LookAtMouse()
    {
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);
        if(plane.Raycast(mouseRay, out float hitDistance))
        {
            Vector3 hitpoint = mouseRay.GetPoint(hitDistance);
            transform.LookAt(hitpoint);
        }

    }
    public void OnShoot(InputAction.CallbackContext context)
    {
        GameObject newbullet = Instantiate(bullet, fireposition.transform);
        
        Rigidbody bulletRB = newbullet.GetComponent<Rigidbody>();
        newbullet.gameObject.transform.parent = null;
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);
        if (plane.Raycast(mouseRay, out float hitDistance))
        {
            Vector3 hitpoint = mouseRay.GetPoint(hitDistance);
            newbullet.transform.LookAt(hitpoint);
            bulletRB.AddForce(newbullet.transform.forward * 1000);
        }
        
    }
}
