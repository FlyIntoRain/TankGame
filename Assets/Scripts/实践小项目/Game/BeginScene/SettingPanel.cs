using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingPanel : BasePanel<SettingPanel>
{
    public CustomGUISlider sliderMusic;
    public CustomGUISlider sliderSound;
    public CustomGUIToggle toggleMusic;
    public CustomGUIToggle toggleSound;
    public CustomGUIButton btnClose;
    // Start is called before the first frame update
    void Start()
    {
        sliderMusic.changeValue += (value) =>
        {
            GameDataManage.Instance.ChangeBKValue(value);
        };
        sliderSound.changeValue += (value) =>
        {
            GameDataManage.Instance.ChangeSoundValue(value);
        };
        toggleMusic.changeValue += (value) =>
        {
            GameDataManage.Instance.OpenOrCloseBKMusic(value);
        };
        toggleSound.changeValue += (value) =>
        {
            GameDataManage.Instance.OpenOrCloseSound(value);
        };
        btnClose.clickEvent += () =>
        {
            HideMe();
            if(SceneManager.GetActiveScene().name=="GameScene")
            {
                GamePanel.Instance.ShowMe();
                
            }
            if (SceneManager.GetActiveScene().name == "BeginScene")
            {
                BeginPanel.Instance.ShowMe();
            
            }
           
        };

        HideMe();
    }

    public void UpdatePanelInfo()
    {
        MusicData data=GameDataManage.Instance.musicData;
        sliderMusic.nowValue = data.bkValue;
        sliderSound.nowValue = data.soundValue;
        toggleMusic.isSel = data.isOpenBK;
        toggleSound.isSel = data.isOpenSound;
    }

    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }
    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
