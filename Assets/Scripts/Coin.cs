using System.Collections;
using System.Collections.Generic;
using ObjectPool;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private void Update()
    {
        if (PlayerController.Instance.transform.position.y - transform.position.y > 6)
        {
            // 玩家高于此金币6个单位时，删除此金币
            if (!PoolManager.Instance.PushObj(
                    gameObject,
                    PlatformCreateManager.Instance.GetCoinPoolName()))
                Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 玩家碰到金币时，增加金币数量，有双倍金币技能时增加双倍
            GameManager.Instance.AddCoin
                (vaule: GameManager.Instance.isDoubleCoinEnabled ? 2 : 1);
            AudioManager.Instance.PlayAudioClip(AudioConfig.GetCoinSound);
            if (!PoolManager.Instance.PushObj(
                    gameObject,
                    PlatformCreateManager.Instance.GetCoinPoolName()))
                Destroy(gameObject);
        }
    }
}
