using UnityEngine;

public class CaremaController : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform target;          // 绑定主角的Transform

    [Header("位置偏移")]
    public Vector2 offset = Vector2.zero; // 相机相对于主角的偏移量

    [Header("平滑参数")]
    [Range(0.01f, 1f)] public float smoothTime = 0.2f; // 跟随响应速度（值越小越灵敏）

    [Header("边界限制")]
    public bool enableBoundaries = false;
    public float minXBoundary = -10; // 最小边界X坐标
    public float maxXBoundary = 10;   // 最大边界坐标

    private Vector3 _velocity = Vector3.zero;  // 平滑阻尼的速度缓存

    private void LateUpdate()
    {
        if (target == null) return;

        // 计算目标位置（保持当前Z轴）
        Vector3 targetPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z
        );

        // 应用边界限制
        if (enableBoundaries)
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x, minXBoundary, maxXBoundary);
        }

        // 使用SmoothDamp平滑移动
        transform.position = Vector3.SmoothDamp(
            current: transform.position,
            target: targetPosition,
            currentVelocity: ref _velocity,
            smoothTime: smoothTime
        );
    }

    // 动态切换目标（例如切换操控角色时）
    public void SetTarget(Transform newTarget) => target = newTarget;

    //// 调试边界可视化
    //private void OnDrawGizmosSelected()
    //{
    //    if (!enableBoundaries) return;
    //    Gizmos.color = Color.cyan;
    //    Vector3 center = (minBoundary + maxBoundary) * 0.5f;
    //    Vector3 size = maxBoundary - minBoundary;
    //    Gizmos.DrawWireCube(center, size);
    //}
}
