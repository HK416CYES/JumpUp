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
    /// Íæ¼ÒËÀÍö¼ì²â
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Íæ¼ÒËÀÍö");
            UIManager.Instance.DeadPanel.SetActive(true); // ÏÔÊ¾ËÀÍöÃæ°å
            GameManager.Instance.Pause(); // ÔİÍ£ÓÎÏ·
        }
    }
}
