using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopButton : MonoBehaviour
{
    private Button button;
    public int costValue;//按钮需要的金币数量
    public GameObject btnMask;//按钮黑色遮罩
    public GameObject btnIsBuied;//按钮已购买提示
    public TextMeshProUGUI cost;//需要的金币数量
    public bool isSkillEnabled = false;// 技能是否已启用

    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<Button>();
        button.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        cost.text = costValue.ToString(); // 更新按钮上的金币数量文本

        BtnStateUpdate();
    }

    /// <summary>
    /// 按钮状态更新方法
    /// </summary>
    private void BtnStateUpdate()
    {
        if (isSkillEnabled)
        {
            btnIsBuied.SetActive(true); // 显示为已购买状态
            button.enabled = false; // 禁用按钮
            return;
        }
        if (GameManager.Instance.coins >= costValue)
        {
            //玩家持有金币大于本按钮所需，并且技能未启用
            btnMask.SetActive(false);// 隐藏遮罩
            button.enabled = true; // 启用按钮
        }
        else
        {
            btnMask.SetActive(true); // 显示遮罩
            button.enabled = false; // 禁用按钮
        }
    }

    /// <summary>
    /// 按钮注册事件:二段跳
    /// </summary>
    public void Btn_Skill_DoubleJump()
    {
        isSkillEnabled = true;
        GameManager.Instance.AddCoin(-costValue); // 扣除金币
        AudioManager.Instance.PlayAudioClip(AudioConfig.BuyOrSell); // 播放购买音效
        PlayerController.Instance.isDoubleJumpEnabled = true; // 启用二段跳技能
    }

    /// <summary>
    /// 按钮注册事件:超级跳
    /// </summary>
    public void Btn_Skill_SuperJump(float vaule)
    {
        isSkillEnabled = true;
        GameManager.Instance.AddCoin(-costValue); // 扣除金币
        AudioManager.Instance.PlayAudioClip(AudioConfig.BuyOrSell); // 播放购买音效
        PlayerController.Instance.jumpForce *= vaule; // 增加跳跃力
    }

    /// <summary>
    /// 按钮注册事件:双倍金币
    /// </summary>
    public void Btn_Skill_DoubleCoin()
    {
        isSkillEnabled = true; // 标记技能已启用
        GameManager.Instance.AddCoin(-costValue); // 扣除金币
        AudioManager.Instance.PlayAudioClip(AudioConfig.BuyOrSell); // 播放购买音效
        GameManager.Instance.isDoubleCoinEnabled = true; // 启用双倍金币技能
    }
}
