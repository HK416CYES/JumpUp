using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; set; }

    public float moveSpeed = 5; // Speed of the player
    public float jumpForce = 13; // Force applied when jumping
    public GameObject player;
    public Transform landCheckPos1;
    public Transform landCheckPos2;
    private Rigidbody2D rb;
    private CapsuleCollider2D cc;
    private Animator animator;
    private bool isAttacking = false; // 是否正在攻击
    private float attackTimer;
    private float attackCD = 1; // 攻击冷却时间
    private float TNMessageShowTimer = 0;
    private bool landCheck = true;//是否启用地面检测

    public bool isDoubleJumpEnabled = false; // 是否启用二段跳技能
    private int doubleJumpCount = 0; // 二段跳计数

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;// 刚体平滑插值
        cc = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
        attackTimer = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        AnimationUpdate();
        JumpUpdate();
        JumpEnd_cc_Update();
        LandCheckUpdate();
        //AttackUpdate();
    }

    void FixedUpdate()
    {
        RunFixedUpdate();
    }

    /// <summary>
    /// 跳跃检测
    /// </summary>
    private void JumpUpdate()
    {
        if (animator.GetBool("isJump"))
        {
            if (doubleJumpCount >= 2)
            {
                return;//玩家已经跳过两次，禁止跳跃
            }
            else
            {
                if (!isDoubleJumpEnabled)
                {
                    return;//玩家只跳过一次，且没有激活二段跳技能，禁止跳跃
                }
            }
        }
        //仅在玩家在地面上时，或者激活二段跳技能已经跳过一次时允许跳跃
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }
    /// <summary>
    /// 跳跃方法
    /// </summary>
    private void Jump()
    {
        rb.totalForce = Vector2.zero; // 清除之前的力
        rb.velocity = new Vector2(rb.velocity.x, 0); // 重置y轴速度，防止跳跃时叠加速度
        Vector2 jumpVelocity = new Vector2(0, jumpForce);
        rb.AddForce(jumpVelocity, ForceMode2D.Impulse);
        AudioManager.Instance.PlayAudioClip(AudioConfig.Jump); // 播放跳跃音效
        doubleJumpCount++; // 增加跳跃计数
    }

    /// <summary>
    /// 检测腾空结束恢复碰撞体
    /// </summary>
    private void JumpEnd_cc_Update()
    {
        if (!animator.GetBool("isJump")) return;//如果不在空中则不检测
        if (rb.velocity.y>0)//玩家在上升中
        {
            cc.isTrigger = true;//跳跃时禁用碰撞体
            landCheck = false;//禁用地面检测
        }
        else//玩家在下坠或水平移动中
        {
            cc.isTrigger = false;//恢复碰撞体
            landCheck = true;//启用地面检测
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            //AudioManager.Instance.PlayAudioClip(AudioConfig.Land); // 播放落地音效
            doubleJumpCount = 0;//碰撞到地面时重置二段跳计数器
        }
    }

    /// <summary>
    /// 玩家移动逻辑
    /// </summary>
    private void RunFixedUpdate()
    {
        bool canMoveRight = true;
        bool canMoveLeft = true;
        if (transform.position.x >= 20)
        {
            canMoveRight = false;
            if (Time.time - TNMessageShowTimer > 3)//距离上一次提示过去5秒
            {
                ToastNotification.Show("到达地图边界，无法继续向右移动！", 2.5f, "Error");
                TNMessageShowTimer = Time.time;
            }
        }
        if (transform.position.x <= -20)
        {
            canMoveLeft = false;
            if (Time.time - TNMessageShowTimer > 3)//距离上一次提示过去5秒
            {
                ToastNotification.Show("到达地图边界，无法继续向左移动！", 2.5f, "Error");
                TNMessageShowTimer = Time.time;
            }
        }
        if (isAttacking) return;

        float horizontal = 0f;
        if (Input.GetKey(KeyCode.A) && canMoveLeft)
        {
            horizontal = -1f;
            animator.SetBool("isRun", true);
        }
        else if (Input.GetKey(KeyCode.D) && canMoveRight)
        {
            horizontal = 1f;
            animator.SetBool("isRun", true);
        }
        else
        {
            animator.SetBool("isRun", false);
        }

        // 只修改x方向速度，保留y方向速度
        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);
    }

    /// <summary>
    /// 控制玩家动画
    /// </summary>
    private void AnimationUpdate()
    {
        if (rb.velocity.x > 0)//玩家在向右移动
        {
            player.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (rb.velocity.x < 0)//玩家在向左移动
        {
            player.transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    /// <summary>
    /// 检查是否在地面上
    /// </summary>
    private void LandCheckUpdate()
    {
        if (!landCheck) return;

        float checkRadius = 0.2f;
        // 只检测地面层，假设地面层为"Ground"
        int groundLayer = LayerMask.GetMask("Ground");
        // 检测是否有碰撞体
        if (Physics2D.OverlapCircle(landCheckPos1.position, checkRadius, groundLayer) || 
            Physics2D.OverlapCircle(landCheckPos2.position, checkRadius, groundLayer))
        {
            animator.SetBool("isJump", false);
        }
        else
        {
            animator.SetBool("isJump", true);
        }
    }

    /// <summary>
    /// 攻击方法
    /// </summary>
    private void AttackUpdate()
    {
        if (Time.time - attackTimer < attackCD) return; // 如果在冷却时间内，不允许攻击
        if (animator.GetBool("isJump")) return; // 在空中时不攻击
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            animator.SetTrigger("attack");
            attackTimer = Time.time;
            isAttacking = true;
        }
        else
        {
            isAttacking = false;
        }
    }

    public void EndAttack()
    {
        isAttacking = false; // 攻击结束，允许移动
    }
}
