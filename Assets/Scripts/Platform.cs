using System.Collections;
using System.Collections.Generic;
using ObjectPool;
using UnityEngine;

public class Platform : MonoBehaviour
{
    public bool isdefult = false;// 是否是默认平台
    public float moveSpeed = 2f; // 平台移动速度
    public float ToggleCD = 2; // 平台移动切换时间间隔
    private Vector2 direction = Vector2.left; // 平台移动方向
    private float ToggleTimer = 0f; // 用于控制平台移动的定时器

    // Start is called before the first frame update
    void Start()
    {
        RegisterAsActivePlatform();
    }

    private void OnEnable()
    {
        RegisterAsActivePlatform();
    }

    private void OnDisable()
    {
        if (PlatformCreateManager.Instance != null)
            PlatformCreateManager.Instance.platformsActive.Remove(this);
    }

    private void RegisterAsActivePlatform()
    {
        if (!isdefult && PlatformCreateManager.Instance != null &&
            !PlatformCreateManager.Instance.platformsActive.Contains(this))
        {
            PlatformCreateManager.Instance.platformsActive.Add(this);
            PlatformCreateManager.Instance.platformsActive.Sort(
                (left, right) => left.transform.position.y.CompareTo(right.transform.position.y));
        }
    }

    public void ActivateAsRuntimePlatform()
    {
        isdefult = false;
        RegisterAsActivePlatform();
    }

    // Update is called once per frame
    void Update()
    {
        //MoveUpadte();
        //MoveDritUpdate();

        //玩家高于此平台6个单位时，删除此平台
        if (PlayerController.Instance.transform.position.y - transform.position.y > 6)
        {
            //更新玩家死亡触发器位置
            DieTrigger.Instance.transform.position =
                new Vector2(DieTrigger.Instance.transform.position.x, transform.position.y);
            //删除本平台
            PlatformCreateManager.Instance.platformsActive.Remove(this);
            PlatformCreateManager.Instance.CreateNewPlatform();
            if (!PoolManager.Instance.PushObj(
                    gameObject,
                    PlatformCreateManager.Instance.GetPoolName(this)))
                Destroy(gameObject);
        }
    }

    private void MoveDritUpdate()
    {
        if (Time.time - ToggleTimer > ToggleCD)
        {
            int ramIndex = Random.Range(0, 2);
            switch (ramIndex)
            {
                case 0:
                    direction = Vector2.left; // 向左移动
                    break;
                case 1:
                    direction = Vector2.right; // 向右移动
                    break;
            }
            float ramSpeed = Random.Range(0.5f, 3f);
            moveSpeed = ramSpeed; // 随机移动速度
            ToggleTimer = Time.time;
        }
    }

    private void MoveUpadte()
    {
        transform.Translate(direction * moveSpeed * Time.deltaTime);
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        Invoke("DestoryMySelf", 5);
    //    }
    //}

    private void DestoryMySelf()
    {
        PlatformCreateManager.Instance.platformsActive.Remove(this);
        PlatformCreateManager.Instance.CreateNewPlatform();
        if (!PoolManager.Instance.PushObj(
                gameObject,
                PlatformCreateManager.Instance.GetPoolName(this)))
            Destroy(gameObject);
    }
}

