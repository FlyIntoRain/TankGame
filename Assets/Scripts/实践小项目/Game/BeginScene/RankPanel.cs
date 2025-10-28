using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : BasePanel<RankPanel>
{
    public CustomGUIButton close;
    private List<CustomGUILabel> labRank=new List<CustomGUILabel>();
    private List<CustomGUILabel> labName=new List<CustomGUILabel>();
    private List<CustomGUILabel> labScore=new List<CustomGUILabel>();  
    private List<CustomGUILabel> labTime=new List<CustomGUILabel>();
    // Start is called before the first frame update
    void Start()
    {
        for(int i = 1; i <= 4; i++)
        {
            
            labRank.Add(this.transform.Find("labRank" + " (" + i + ")").GetComponent<CustomGUILabel>());
            labName.Add(this.transform.Find("labPName" + " (" + i + ")").GetComponent<CustomGUILabel>());
            labScore.Add(this.transform.Find("labScore" + " (" + i + ")").GetComponent<CustomGUILabel>());
            labTime.Add(this.transform.Find("labTime" + " (" + i + ")").GetComponent<CustomGUILabel>());
        }
        close.clickEvent += () =>
        {
            
            HideMe();
            BeginPanel.Instance.ShowMe();
        };
        GameDataManage.Instance.AddRankInfo("123",100,8432);

        HideMe();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }
    public void UpdatePanelInfo()
    {
        List<RankInfo> list=GameDataManage.Instance.rankData.list;
        for(int i=0; i<list.Count; i++)
        {
            RankInfo info=list[i];
            labName[i].content.text=info.name;
            labScore[i].content.text = info.score.ToString();
            int time=(int)info.time;
            labTime[i].content.text = "";
            if (time / 3600 > 0)
            {
                labTime[i].content.text += time / 3600 + " ±";
            }
            if (time % 3600 / 60 > 0 || labTime[i].content.text != "")
            {
                labTime[i].content.text += time % 3600 / 60 + "∑÷";
            }
            labTime[i].content.text += time % 60 + "√Î";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
