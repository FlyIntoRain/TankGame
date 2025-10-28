using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    // Start is called before the first frame update
    public float time = 2f;
    void Start()
    {
        Destroy(this.gameObject,time);  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
