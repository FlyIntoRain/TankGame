using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponObj : MonoBehaviour
{
    public GameObject bullet;
    public Transform[] shootPos;
    public TankBase father;

    public void SetFather(TankBase tank)
    {
        this.father = tank;
    }

    public void Fire()
    {
        for(int i=0;i<shootPos.Length;i++)
        {
            GameObject obj = Instantiate(bullet, shootPos[i].position, shootPos[i].rotation);
            BulletObj bulletScript = obj.GetComponent<BulletObj>();
            bulletScript.SetFather(this.father);
        }
    }
}
