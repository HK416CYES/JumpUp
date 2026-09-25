using UnityEngine;

/// <summary>
/// 事件类型枚举
/// </summary>
public enum E_EventType {
    /// <summary>
    /// 怪物死亡事件 参数：Monster
    /// </summary>
    E_Monster_Dead,

    /// <summary>
    /// 玩家获取奖励 参数：int
    /// </summary>
    E_Player_GetReward,

    /// <summary>
    /// 测试用 参数：无
    /// </summary>
    E_Test,

    /// <summary>
    /// 场景切换时的进度变化
    /// </summary>
    E_SceneLoadChange,

    E_Input_Skill1,
    E_Input_Skill2,
    E_Input_Skill3,

    /// <summary>
    /// 水平轴
    /// </summary>
    E_Input_Horizontal,

    /// <summary>
    /// 垂直轴
    /// </summary>
    E_Input_Vertical
}