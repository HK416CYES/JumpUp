using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct PlatformPrefab
{
    public string platformName;
    public GameObject platformObject;
    public float maxDisX;
    public float minDisX;
    public int weight;
}

public class PlatformCreateManager : LuaBehaviourAdapter
{
    public static PlatformCreateManager Instance { get; set; }
    public List<Platform> platformsActive = new();
    public PlatformPrefab[] platformPrefabs;
    public GameObject coinObject;
    [Range(1, 100)] public int coinProbability = 5;
    public float minX = -10, maxX = 10, maxHeight = 2.5f, minHeight = 1.5f;
    private void Awake() { Instance = this; BindLua("gameplay.PlatformCreateManager"); LuaCall("Awake"); }
    private void Start() => LuaCall("Start");
    public void CreateNewPlatform() => LuaCall("CreateNewPlatform");
    public string GetPoolName(Platform platform) {
        var result = LuaCallWithResult("GetPoolName", platform);
        return result is { Length: > 0 } ? result[0] as string : platform.name;
    }
    public string GetCoinPoolName() {
        var result = LuaCallWithResult("GetCoinPoolName");
        return result is { Length: > 0 } ? result[0] as string : coinObject?.name;
    }
    protected override void OnDestroy() { if (Instance == this) Instance = null; base.OnDestroy(); }
}
