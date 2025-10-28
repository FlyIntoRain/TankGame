using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public GameObject[] reward;
    public GameObject eff;
    private void OnTriggerEnter(Collider other)
    {
        int rangeInt = Random.Range(0, 100);
        if (rangeInt < 50)
        {
            rangeInt = Random.Range(0, reward.Length);
            Instantiate(reward[rangeInt], this.transform.position, Quaternion.identity);
        }
        GameObject geteff = Instantiate(eff, this.transform.position, Quaternion.identity);
        AudioSource audioSource = geteff.GetComponent<AudioSource>();
        audioSource.volume = GameDataManage.Instance.musicData.soundValue;
        audioSource.mute = !GameDataManage.Instance.musicData.isOpenSound;
        audioSource.Play();
        Destroy(gameObject);
    }
}
