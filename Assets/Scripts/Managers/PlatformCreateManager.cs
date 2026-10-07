using System;
using System.Collections.Generic;
using ObjectPool;
using UnityEngine;

[Serializable]
public struct PlatformPrefab
{
    public string platformName;       // 平台名称
    public GameObject platformObject; // 平台对象
    public float maxDisX;             // 该平台的最大随机水平距离
    public float minDisX;             // 该平台的最小随机水平距离
    public int weight;                // 平台生成权重
}

public class PlatformCreateManager : MonoBehaviour
{
    public static PlatformCreateManager Instance { get; set; }

    //当前场景中所有实例化的平台列表
    public List<Platform> platformsActive = new List<Platform>();
    public PlatformPrefab[] platformPrefabs; // 平台预制体
    public GameObject coinObject;     // 平台上生成的金币对象
    [Range(1, 100)]
    public int coinProbability = 5; // 硬币生成概率，1-100之间
    public float minX = -10f;         // 场景最左边界
    public float maxX = 10f;          // 场景最右边界
    public float maxHeight = 2.5f;
    public float minHeight = 1.5f; // 平台生成的Y坐标范围
    private int allWeight = 0; // 所有平台的权重总和
    private Vector3? lastGeneratedPosition;
    private bool _runtimePrefabsReady;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        LoadRuntimePrefabs();
    }

    private void LoadRuntimePrefabs()
    {
        var pendingCount = platformPrefabs.Length + 1;
        void CompleteOne()
        {
            pendingCount--;
            if (pendingCount > 0) return;
            CalculateAllWeightOnStart();
            _runtimePrefabsReady = true;
        }

        for (var i = 0; i < platformPrefabs.Length; i++)
        {
            var index = i;
            var resourceName = platformPrefabs[index].platformObject == null
                ? platformPrefabs[index].platformName
                : platformPrefabs[index].platformObject.name;
            GameResourceManager.Instance.LoadAsync<GameObject>($"Assets/ArtRes/prefab/{resourceName}.prefab", prefab =>
            {
                if (prefab != null) platformPrefabs[index].platformObject = prefab;
                CompleteOne();
            });
        }

        var coinName = coinObject == null ? "Coin" : coinObject.name;
        GameResourceManager.Instance.LoadAsync<GameObject>($"Assets/ArtRes/prefab/{coinName}.prefab", prefab =>
        {
            if (prefab != null) coinObject = prefab;
            CompleteOne();
        });
    }

    /// <summary>
    /// 遍历所有平台预制体，计算它们的权重总和。
    /// </summary>
    private void CalculateAllWeightOnStart()
    {
        allWeight = 0;
        for (int i = 0; i < platformPrefabs.Length; i++)
        {
            allWeight += platformPrefabs[i].weight;
        }
    }

    /// <summary>
    /// 创建一个新的平台，并将其添加到平台列表中。
    /// 新平台会在当前最上方的平台附近生成，生成位置受左右边界和间距限制，
    /// 以保证平台不会超出场景范围或重叠。
    /// </summary>
    public void CreateNewPlatform()
    {
        platformsActive.RemoveAll(platform => platform == null || !platform.gameObject.activeInHierarchy);
        if (!_runtimePrefabsReady || platformPrefabs.Length == 0 || allWeight <= 0) return;

        // 根据权重随机选择一个平台类型
        int ramIndex = UnityEngine.Random.Range(1, allWeight + 1);
        int currentWeight = 0;
        PlatformPrefab selectedPlatform = platformPrefabs[0];
        foreach (var pp in platformPrefabs)
        {
            currentWeight += pp.weight;
            if (ramIndex <= currentWeight)//随机的数字位于当前平台权重范围，选择该平台
            {
                selectedPlatform = pp;
                break;
            }
        }

        // 优先沿用仍在场的平台；如果连续回收使列表暂时为空，
        // 则从上一次生成位置续接，避免无限模式在高处断链。
        Vector3 lastPos;
        if (platformsActive.Count > 0)
            lastPos = platformsActive[platformsActive.Count - 1].transform.position;
        else if (lastGeneratedPosition.HasValue)
            lastPos = lastGeneratedPosition.Value;
        else
            return;

        // 连续回收多个旧平台时，活动列表可能尚未保留上一次新平台；
        // 始终以前一次生成的平台为优先基准，保持生成链的高度间距。
        if (lastGeneratedPosition.HasValue && lastGeneratedPosition.Value.y > lastPos.y)
            lastPos = lastGeneratedPosition.Value;
        //是否向左生成，否则向右
        bool isLeft = UnityEngine.Random.Range(0, 2) == 0;
        //新平台Y坐标
        float newY = lastPos.y + UnityEngine.Random.Range(minHeight, maxHeight);

        float newX;
        float maxDisX = selectedPlatform.maxDisX;
        float minDisX = selectedPlatform.minDisX;

        if (isLeft)
        {
            float leftLimit = Mathf.Max(minX, lastPos.x - maxDisX);
            float rightLimit = lastPos.x - minDisX;
            if (rightLimit < leftLimit)
            {
                leftLimit = lastPos.x + minDisX;
                rightLimit = Mathf.Min(maxX, lastPos.x + maxDisX);
            }
            newX = UnityEngine.Random.Range(leftLimit, rightLimit);
        }
        else
        {
            float leftLimit = lastPos.x + minDisX;
            float rightLimit = Mathf.Min(maxX, lastPos.x + maxDisX);
            if (leftLimit > rightLimit)
            {
                rightLimit = lastPos.x - minDisX;
                leftLimit = Mathf.Max(minX, lastPos.x - maxDisX);
            }
            newX = UnityEngine.Random.Range(leftLimit, rightLimit);
        }

        Vector3 newPos = new Vector3(newX, newY, 0);
        lastGeneratedPosition = newPos;

        // 实例化新平台
        var platformObject = PoolManager.Instance.GetObj(
            selectedPlatform.platformObject,
            selectedPlatform.platformObject.name,
            newPos,
            Quaternion.identity);
        var platform = platformObject.GetComponent<Platform>();
        if (platform != null)
            platform.ActivateAsRuntimePlatform();

        //10%的概率生成金币
        ramIndex = UnityEngine.Random.Range(1, 101);
        if (ramIndex <= coinProbability)
        {
            PoolManager.Instance.GetObj(
                coinObject,
                coinObject.name,
                newPos + Vector3.up,
                Quaternion.identity);
        }
    }

    public string GetPoolName(Platform platform)
    {
        foreach (var prefab in platformPrefabs)
        {
            if (prefab.platformObject == null) continue;

            string prefabName = prefab.platformObject.name;
            if (platform.name == prefabName || platform.name == $"{prefabName}(Clone)")
                return prefabName;
        }

        return platform.name;
    }

    public string GetCoinPoolName()
    {
        return coinObject == null ? null : coinObject.name;
    }
}
