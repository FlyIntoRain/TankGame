using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    public CustomGUILabel labScore;
    public CustomGUILabel labTime;

    public CustomGUIButton btnSetting;
    public CustomGUIButton btnQuit;

    public CustomGUITexture texMaxHp;
    public CustomGUITexture texHP;
    [HideInInspector]
    public int nowScore=0;
    public int hpw = 350;
    [HideInInspector]
    public float nowTime = 0;
    private int time = 0;
    // Start is called before the first frame update
    void Start()
    {
        btnSetting.clickEvent += () =>
        {
            SettingPanel.Instance.ShowMe();
            Time.timeScale = 0;
        };
        btnQuit.clickEvent += () =>
        {
            QuitPanel.Instance.ShowMe();
            Time.timeScale = 0;
        };

    }

    // Update is called once per frame
    void Update()
    {
        nowTime+=Time.deltaTime;
        time = (int)nowTime;
        labTime.content.text = "";
        if (time / 3600 > 0)
        {
            labTime.content.text += time / 3600 + " ±";
        }
        if (time % 3600 / 60 > 0 || labTime.content.text != "")
        {
            labTime.content.text += time % 3600 / 60 + "∑÷";
        }
        labTime.content.text += time % 60 + "√Î";
    }
    public void AddScore(int score)
    {
        nowScore += score;
        labScore.content.text = score.ToString();
    }
   
    public void UpdateMaxHp(int NowMaxHp,int maxHp)
    {
        texMaxHp.guiPos.width = (float)NowMaxHp / maxHp * hpw;
        hpw= (int)texMaxHp.guiPos.width;
    }
    public void UpdateHP(int maxHP,int HP)
    {
        texHP.guiPos.width=(float)HP/maxHP*hpw;
    }
}
