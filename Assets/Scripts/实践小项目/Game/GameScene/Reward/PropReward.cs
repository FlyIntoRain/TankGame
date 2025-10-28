using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum E_PropType
{
    atk,
    def,
    Hp,
    MaxHp,
}
public class PropReward : MonoBehaviour
{
    public E_PropType type= E_PropType.def;
    public int changeValue = 2;
    public GameObject eff;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerTank player=other.GetComponent<PlayerTank>();
            switch (type)
            {
                case E_PropType.atk:
                    player.atk += changeValue;
                    break;
                case E_PropType.def:
                    player.def += changeValue;
                    break;
                case E_PropType.Hp:
                    player.Hp += changeValue;
                    if(player.Hp>player.maxHp)
                        player.Hp = player.maxHp;
                    GamePanel.Instance.UpdateHP(player.maxHp, player.Hp);
                    break;
                case E_PropType.MaxHp:
                    player.maxHp += changeValue;
                    GamePanel.Instance.UpdateMaxHp(player.maxHp, player.maxHp - changeValue);
                    break;
                default:
                    break;
            }
            GameObject geteff= Instantiate(eff, this.transform.position, Quaternion.identity);
            AudioSource audioSource = geteff.GetComponent<AudioSource>();
            audioSource.volume = GameDataManage.Instance.musicData.soundValue;
            audioSource.mute = !GameDataManage.Instance.musicData.isOpenSound;
            audioSource.Play();
            Destroy(this.gameObject);
        }
    }
}
