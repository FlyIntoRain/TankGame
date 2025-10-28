using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TankBase : MonoBehaviour
{
    public int atk;
    public int def;
    public int maxHp;
    public int Hp;
    public Transform TankHead;

    public float moveSpeed=10;
    public float roundSpeed = 100;
    public float headRoundSpeed=100;

    public GameObject DeadEff;
    public abstract void Fire();
    public virtual void Wound(TankBase attacker)
    {
        int dmg=attacker.atk - this.def;
        if (dmg <= 0) return;
        else
        {
            this.Hp -= dmg;
        }
        if(this.Hp <= 0)
        {
            this.Hp = 0;
            this.Die();
        }
    }

    public virtual void Die()
    {
        Destroy(this.gameObject);
        if(DeadEff!=null)
        {
            GameObject effObj = Instantiate(DeadEff, this.transform.position, this.transform.rotation);
            AudioSource audioSource=effObj.GetComponent<AudioSource>();
            audioSource.volume = GameDataManage.Instance.musicData.soundValue;
            audioSource.mute = !GameDataManage.Instance.musicData.isOpenSound; 
            audioSource.Play();
        }
    }

}
