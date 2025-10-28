using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTank : TankBase
{
    public WeaponObj nowWeapon;
    public Transform TankHeadPos;
    public override void Fire()
    {
        if(nowWeapon!=null)
        {
            nowWeapon.Fire();
        }
    }

    public override void Die()
    {
        //base.Die();
        Time.timeScale = 0;
        LosePanel.Instance.ShowMe();
    }

    public override void Wound(TankBase attacker)
    {
        base.Wound(attacker);
        GamePanel.Instance.UpdateHP(this.maxHp,this.Hp);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime*Input.GetAxis("Vertical"));
        this.transform.Rotate(Vector3.up * roundSpeed * Time.deltaTime*Input.GetAxis("Horizontal"));
        TankHead.transform.Rotate(Vector3.up * roundSpeed * Time.deltaTime*Input.GetAxis("Mouse X"));
        if(Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }
    public void ChangeWeapon(WeaponObj weapon)
    {
        if(nowWeapon!=null)
        {
            Destroy(nowWeapon.gameObject);
            nowWeapon = null;
        }
        WeaponObj weaponObj=Instantiate(weapon,TankHeadPos,false);
        nowWeapon=weaponObj;
        nowWeapon.SetFather(this);
    }
}
