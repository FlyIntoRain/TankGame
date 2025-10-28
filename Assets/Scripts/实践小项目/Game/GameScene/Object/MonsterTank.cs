using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterTank : TankBase
{
    private Transform TargetPos;
    public Transform[] randomPos;

    public Transform lookAtTarget;
    public float fireDis = 5;
    public float fireOffsetTime = 2;
    private float nowTime = 0;

    public GameObject bullet;
    public Transform[] firePoint;

    public Texture maxHpBK;
    public Texture HpBK;
    private Rect maxHpReck=new Rect();
    private Rect HpBKReck=new Rect();

    private float showTime = 0f;//显示血条的时间
    public override void Fire()
    {
        for(int i=0;i<firePoint.Length;i++)
        {
            GameObject bulletObj = Instantiate(bullet, firePoint[i].position, firePoint[i].rotation);
            BulletObj obj = bullet.GetComponent<BulletObj>();
            obj.SetFather(this);
        }
    }
    public override void Die()
    {
        base.Die();
        GamePanel.Instance.AddScore(10);
    }
    // Start is called before the first frame update
    void Start()
    {
        RandomPos();
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.LookAt(TargetPos);
        transform.Translate(Vector3.forward*moveSpeed*Time.deltaTime);
        if (Vector3.Distance(this.transform.position, TargetPos.position) < 0.05f)
        {
            RandomPos();
        }

        if(lookAtTarget!=null)
        {
            TankHead.LookAt(lookAtTarget);
            if(Vector3.Distance(this.transform.position, lookAtTarget.position) <= fireDis)
            {
                nowTime += Time.deltaTime;
                if(nowTime >= fireOffsetTime)
                {
                    Fire();
                    nowTime = 0;
                }
            }
        }
    }

    private void RandomPos()
    {
        if (randomPos == null) return;
        TargetPos = randomPos[Random.Range(0, randomPos.Length)];
    }

    private void OnGUI()
    {
        if (showTime > 0)
        {
            showTime-=Time.deltaTime;
            Vector3 screenPos = Camera.main.WorldToScreenPoint(this.transform.position);
            screenPos.y = Screen.height - screenPos.y;
            maxHpReck.x = screenPos.x - 50;
            maxHpReck.y = screenPos.y - 50;
            maxHpReck.height = 15;
            maxHpReck.width = 100;
            HpBKReck.x = screenPos.x - 50;
            HpBKReck.y = screenPos.y - 50;
            HpBKReck.height = 15;
            HpBKReck.width = (float)Hp / maxHp * 100f;
            GUI.DrawTexture(maxHpReck, maxHpBK);
            GUI.DrawTexture(HpBKReck, HpBK);
        }
    }
    public override void Wound(TankBase attacker)
    {
        base.Wound(attacker);
        showTime = 3;
    }
}
