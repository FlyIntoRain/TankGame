using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson2 : MonoBehaviour
{
    public Texture2D texture;
    // Start is called before the first frame update
    void Start()
    {
        //Cursor.visible = false;
        Cursor.lockState= CursorLockMode.Confined;
        Cursor.SetCursor(texture,Vector3.zero,CursorMode.Auto);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
