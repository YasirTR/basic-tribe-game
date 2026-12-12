using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
   
      public float moveSpeed = 5f;
    public float scrollSpeed = 2f;
    public float turnSpeed = 2f;

    private Vector2 camDirection;
     Quaternion rot;
    void Start()
    {
        rot =transform.rotation;
    }
    void Update()
    {
        transform.position +=
            new Vector3(camDirection.x, 0, camDirection.y)
            * moveSpeed * Time.deltaTime;

        // Mouse wheel
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0)
        {
            transform.position += Vector3.up * scroll * scrollSpeed * Time.deltaTime;
        }
        if (Keyboard.current.eKey.isPressed)
        {
            rot.y+=turnSpeed*Time.deltaTime;
            transform.rotation = rot;

        }
         if (Keyboard.current.qKey.isPressed)
        {
           
           rot.y-=turnSpeed*Time.deltaTime;
           transform.rotation = rot;

        }
        
    }

    public void HorizontalMove(int i)
    {
        if(camDirection.x==0)
        {
            camDirection.x = i;
        }
        else
        {
            camDirection.x += i * 0.1f;
        }
    }

    public void VerticalMove(int i)
    {
        if(camDirection.y==0)
        {
            camDirection.y = i;
        }
        else
        {
            camDirection.y += i * 0.1f;
        }
    }

    public void Reset()
    {
        camDirection = Vector2.zero;
    }
}
