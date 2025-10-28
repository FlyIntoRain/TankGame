using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponReward : MonoBehaviour
{
    public GameObject[] weaponObj;
    public GameObject geteff;
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {

            int index = Random.Range(0, weaponObj.Length);
            PlayerTank player = other.GetComponent<PlayerTank>();
            player.ChangeWeapon(weaponObj[index].GetComponent<WeaponObj>());

            GameObject eff = Instantiate(geteff, this.transform.position, Quaternion.identity);

            AudioSource audioSource = eff.GetComponent<AudioSource>();
            audioSource.volume = GameDataManage.Instance.musicData.soundValue;
            audioSource.mute = !GameDataManage.Instance.musicData.isOpenSound;
            audioSource.Play();

            Destroy(this.gameObject);

        }
    }
}
