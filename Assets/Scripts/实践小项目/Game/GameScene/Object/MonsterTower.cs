using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterTower : TankBase
{
    public float fireOffsetTime = 1f;
    private float curTime = 0f;
    public Transform[] shootPos;
    public GameObject bullet;
    public override void Fire()
    {
        for(int i = 0;i<shootPos.Length;i++)
        {
            GameObject obj = Instantiate(bullet, shootPos[i].position, shootPos[i].rotation);
            BulletObj bulletObj= obj.GetComponent<BulletObj>();
            bulletObj.SetFather(this);
        }
    }
    public override void Wound(TankBase attacker)
    {
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        curTime += Time.deltaTime;
        if(curTime>= fireOffsetTime)
        {
            Fire();
            curTime = 0f;
        }
    }
}
