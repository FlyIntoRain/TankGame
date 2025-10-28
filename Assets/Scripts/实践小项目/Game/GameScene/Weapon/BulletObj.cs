using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    public float moveSpeed = 50f;
    public TankBase father;
    public GameObject effobj;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Cube")||
            other.CompareTag("Monster")&&father.CompareTag("Player")||
            other.CompareTag("Player")&&father.CompareTag("Monster"))
        {
            TankBase tank = other.GetComponent<TankBase>();
            if(tank!=null)
            {
                tank.Wound(father);
            }
            if (effobj != null)
            {
                GameObject eff = Instantiate(effobj, this.transform.position, this.transform.rotation);
                AudioSource audioSource = eff.GetComponent<AudioSource>();
                audioSource.volume = GameDataManage.Instance.musicData.soundValue;
                audioSource.mute = !GameDataManage.Instance.musicData.isOpenSound;
                audioSource.Play();
            }
            Destroy(this.gameObject);
        }
        
    }

    public void SetFather(TankBase tank)
    {
        this.father = tank;
    }
}
