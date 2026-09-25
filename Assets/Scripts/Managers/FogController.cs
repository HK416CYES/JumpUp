using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FogController : MonoBehaviour
{
    //三个用于循环的Fog物体
    public GameObject Fog1;
    public GameObject Fog2;
    public GameObject Fog3;
    public bool isGoRight = true; // 是否向右移动
    public float MoveSpeed = 20; // 移动速度
    public bool isCrossed = false;//玩家是否已经通过了Fogs

    // Update is called once per frame
    void Update()
    {
        FogGoUpdate();
        RespawnFogUpdate();
        FogImgUpdate();
        CrossedUpdate();
    }

    /// <summary>
    /// 检测玩家是否通过了Fogs区域
    /// </summary>
    private void CrossedUpdate()
    {
        Vector3 playerPos = PlayerController.Instance.transform.position;
        if (playerPos.y - transform.position.y > 25)
        {
            isCrossed = true;//玩家通过了Fog区域
        }
        else
        {
            isCrossed = false;//玩家没有通过Fog区域
        }
        if (isCrossed)
        {
            //如果玩家通过了Fog区域,则将Fog区域向上移动一个随机高度
            float addRamY = Random.Range(70, 200);
            transform.position = playerPos + new Vector3(0, addRamY, 0);
        }
    }

    /// <summary>
    /// 更新FogUI的透明度
    /// </summary>
    private void FogImgUpdate()
    {
        var player = PlayerController.Instance;
        if (player == null) return;

        float playerPosY = player.transform.position.y;
        if (Mathf.Abs(playerPosY - transform.position.y) > 17)
        {
            //玩家与Fog的Y轴距离大于17时，隐藏Fog
            MyFrameWork.UIManager.Instance.SetFogAlpha(0f);
        }
        else
        {
            float alpha = 1 - Mathf.Abs(playerPosY - transform.position.y) / 17;
            MyFrameWork.UIManager.Instance.SetFogAlpha(alpha);
        }
    }

    /// <summary>
    /// 移动Fog
    /// </summary>
    /// <param name="isRight">是否向右移动，否则向左</param>
    private void FogGoUpdate()
    {
        float addX = isGoRight ? MoveSpeed * Time.deltaTime : MoveSpeed * Time.deltaTime;
        Fog1.transform.position += new Vector3(addX, 0, 0);
        Fog2.transform.position += new Vector3(addX, 0, 0);
        Fog3.transform.position += new Vector3(addX, 0, 0);
    }

    /// <summary>
    /// 当Fog1、Fog2、Fog3中的任意一个超出屏幕后，重置其位置
    /// </summary>
    private void RespawnFogUpdate()
    {
        if (Fog1.transform.localPosition.x >= 124)
        {
            Fog1.transform.localPosition = RespawnPos(isGoRight);
        }
        if (Fog2.transform.localPosition.x >= 124)
        {
            Fog2.transform.localPosition = RespawnPos(isGoRight);
        }
        if (Fog3.transform.localPosition.x >= 124)
        {
            Fog3.transform.localPosition = RespawnPos(isGoRight);
        }
    }

    /// <summary>
    /// 返回Fog向右移动时应该生成的位置
    /// </summary>
    /// <returns></returns>
    private Vector3 RespawnPos(bool isRight)
    {
        if (isRight)
        {
            float minX;
            minX = Mathf.Min(Fog1.transform.localPosition.x, Fog2.transform.localPosition.x, Fog3.transform.localPosition.x);
            return new Vector3(minX - 124, Fog1.transform.localPosition.y, 0);
        }
        else
        {
            float maxX;
            maxX = Mathf.Max(Fog1.transform.localPosition.x, Fog2.transform.localPosition.x, Fog3.transform.localPosition.x);
            return new Vector3(maxX + 124, Fog1.transform.localPosition.y, 0);
        }
    }
}
