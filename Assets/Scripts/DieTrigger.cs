using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DieTrigger : MonoBehaviour
{
    public static DieTrigger Instance { get; set; }

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// 玩家死亡检测
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("玩家死亡");
            MyFrameWork.UIManager.Instance.ShowPanel<DeadPanel>(E_UILayer.Top); // 显示死亡面板
            GameManager.Instance.Pause(); // 暂停游戏
        }
    }
}
