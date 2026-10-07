using System;
using System.Collections;
using System.Collections.Generic;
using Base;
using UnityEngine;
using UnityEngine.Events;
using MyFrameWork;

public class InputMgr : SingletonBase<InputMgr> {
    private bool _isStart = false;
    private readonly Dictionary<E_EventType, InputInfo> _inputDic = new();
    private InputInfo _nowInputInfo;

    /// <summary> 改键时获取输入信息的委托，Update中获取到信息时再通过回调传递 </summary>
    private UnityAction<InputInfo> _getInputInfoCallBack;

    private bool _isBeginCheckInput = false;

    private InputMgr() {
        MonoManager.Instance.AddUpdateListener(InputUpdate);
    }

    private void InputUpdate() {
        if (_isBeginCheckInput && Input.anyKeyDown) {
            InputInfo inputInfo = null;
            var keyCodes = Enum.GetValues(typeof(KeyCode));
            foreach (KeyCode inputKey in keyCodes)
                if (Input.GetKeyDown(inputKey)) {
                    inputInfo = new InputInfo(InputInfo.E_InputType.Down, inputKey);
                    break;
                }

            for (var i = 0; i < 3; i++)
                if (Input.GetMouseButtonDown(i)) {
                    inputInfo = new InputInfo(InputInfo.E_InputType.Down, i);
                    break;
                }

            _getInputInfoCallBack?.Invoke(inputInfo);
            _getInputInfoCallBack = null;
            _isBeginCheckInput = false;
        }

        if (!_isStart) return;

        foreach (var eventType in _inputDic.Keys) {
            _nowInputInfo = _inputDic[eventType];
            if (_nowInputInfo.KeyOrMouse == InputInfo.E_KeyOrMouse.Key)
                switch (_nowInputInfo.InputType) {
                    case InputInfo.E_InputType.Down:
                        if (Input.GetKeyDown(_nowInputInfo.Key)) EventCenter.Instance.EventTrigger(eventType);
                        break;
                    case InputInfo.E_InputType.Up:
                        if (Input.GetKeyUp(_nowInputInfo.Key)) EventCenter.Instance.EventTrigger(eventType);
                        break;
                    case InputInfo.E_InputType.Always:
                        if (Input.GetKey(_nowInputInfo.Key)) EventCenter.Instance.EventTrigger(eventType);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            else
                switch (_nowInputInfo.InputType) {
                    case InputInfo.E_InputType.Down:
                        if (Input.GetMouseButtonDown(_nowInputInfo.MouseID))
                            EventCenter.Instance.EventTrigger(eventType);
                        break;
                    case InputInfo.E_InputType.Up:
                        if (Input.GetMouseButtonUp(_nowInputInfo.MouseID)) EventCenter.Instance.EventTrigger(eventType);
                        break;
                    case InputInfo.E_InputType.Always:
                        if (Input.GetMouseButton(_nowInputInfo.MouseID)) EventCenter.Instance.EventTrigger(eventType);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
        }

        EventCenter.Instance.EventTrigger(E_EventType.E_Input_Horizontal, Input.GetAxis("Horizontal"));
        EventCenter.Instance.EventTrigger(E_EventType.E_Input_Vertical, Input.GetAxis("Vertical"));
    }

    /// <summary> 开启或关闭输入管理器 </summary>
    public void StartOrStopInputMgr(bool isStart) {
        _isStart = isStart;
    }

    /// <summary> 改键方法（键盘） </summary>
    public void ChangeKeyboardInfo(E_EventType eventType, KeyCode key, InputInfo.E_InputType inputType) {
        if (!_inputDic.ContainsKey(eventType)) { // 初始化
            _inputDic.Add(eventType, new InputInfo(inputType, key));
        }
        else { // 改键
            _inputDic[eventType].KeyOrMouse = InputInfo.E_KeyOrMouse.Key;
            _inputDic[eventType].Key = key;
            _inputDic[eventType].InputType = inputType;
        }
    }

    /// <summary> 改键方法（鼠标） </summary>
    public void ChangeMouseInfo(E_EventType eventType, int mouseID, InputInfo.E_InputType inputType) {
        if (!_inputDic.ContainsKey(eventType)) { // 初始化
            _inputDic.Add(eventType, new InputInfo(inputType, mouseID));
        }
        else { // 改键
            _inputDic[eventType].KeyOrMouse = InputInfo.E_KeyOrMouse.Mouse;
            _inputDic[eventType].MouseID = mouseID;
            _inputDic[eventType].InputType = inputType;
        }
    }

    /// <summary> 移除键位 </summary>
    public void RemoveInputInfo(E_EventType eventType) {
        _inputDic.Remove(eventType);
    }

    public void GetInputInfo(UnityAction<InputInfo> callBack) {
        _getInputInfoCallBack = callBack;
        MonoManager.Instance.StartCoroutine(BeginCheckInput());
    }

    private IEnumerator BeginCheckInput() {
        yield return null;
        _isBeginCheckInput = true;
    }
}