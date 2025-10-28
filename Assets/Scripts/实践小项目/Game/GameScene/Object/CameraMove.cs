using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Transform TargetPlayer;
    private Vector3 pos;
    public float height= 29.6f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (TargetPlayer == null) return;
        pos.x = TargetPlayer.position.x;
        pos.y=height;
        pos.z = TargetPlayer.position.z;
        this.transform.position = pos;

    }
}
