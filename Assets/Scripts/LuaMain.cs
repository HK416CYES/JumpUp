using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LuaMain : MonoBehaviour {
    // Start is called before the first frame update
    private void Start() {
        LuaManager.Instance.Init();
        LuaManager.Instance.DoLuaFile("Main");
    }

    // Update is called once per frame
    private void Update()
    {
    }
}