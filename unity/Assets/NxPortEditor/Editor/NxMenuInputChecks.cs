using System;
using NxPort;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
public static class NxMenuInputChecks {
    static void Pump(Gamepad pad,GamepadState state,InputSystemUIInputModule module){
        typeof(InputSystem).GetMethod("Update",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static,null,new[]{typeof(InputUpdateType)},null).Invoke(null,new object[]{InputUpdateType.Dynamic});
        InputState.Change(pad,state);module.Process();
    }
    public static void Run(){RunCase(false);RunCase(true);}
    static void RunCase(bool usage){
        var pad=NxGamepad.CreatePad();var root=new GameObject("Switch UI test",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var module=root.GetComponent<InputSystemUIInputModule>();var system=root.GetComponent<EventSystem>();EventSystem.current=system;
        typeof(InputSystemUIInputModule).GetMethod("Awake",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(module,null);
        typeof(InputSystemUIInputModule).GetMethod("OnEnable",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(module,null);
        var target=new GameObject("Selected action",typeof(RectTransform),typeof(Button),typeof(NxMenuCancelSpy));int clicks=0;target.GetComponent<Button>().onClick.AddListener(()=>clicks++);
        var old=ScriptableObject.CreateInstance<InputActionAsset>();var map=new InputActionMap("Old UI");old.AddActionMap(map);
        var oldSubmit=map.AddAction("Submit",InputActionType.Button,usage?"*/{Submit}":"<Gamepad>/buttonSouth");var oldCancel=map.AddAction("Cancel",InputActionType.Button,usage?"*/{Cancel}":"<Gamepad>/buttonEast");
        var submitRef=InputActionReference.Create(oldSubmit);var cancelRef=InputActionReference.Create(oldCancel);module.submit=submitRef;module.cancel=cancelRef;old.Enable();
        var jump=new InputAction("Gameplay jump",InputActionType.Button,"<NxSwitchGamepad>/buttonSouth");int jumps=0;jump.performed+=_=>jumps++;jump.Enable();
        var policy=root.AddComponent<NxMenuInput>();
        try{
            policy.Bind(module);system.SetSelectedGameObject(target);
            int accepted=0,cancelled=0;module.submit.action.performed+=_=>accepted++;module.cancel.action.performed+=_=>cancelled++;
            Pump(pad,new GamepadState(),module);
            Pump(pad,NxGamepad.MapState(new NxbPad{buttons=(ulong)NxButton.A}),module);
            Debug.Log("[switch-ui-debug] accepted="+accepted+" cancelled="+cancelled+" jump="+jumps+" east="+pad.buttonEast.isPressed+" submit controls="+module.submit.action.controls.Count+" enabled="+module.submit.action.enabled);
            if(accepted!=1||cancelled!=0||jumps!=0)throw new Exception("physical A does not exclusively confirm in UI");
            if(clicks!=1)throw new Exception("A did not reach selected native Button.OnSubmit");
            Pump(pad,new GamepadState(),module);
            Pump(pad,NxGamepad.MapState(new NxbPad{buttons=(ulong)NxButton.B}),module);
            if(accepted!=1||cancelled!=1||jumps!=1||clicks!=1||target.GetComponent<NxMenuCancelSpy>().Calls!=1)throw new Exception("B cancels menu, but gameplay jump must retain South binding");
            policy.Restore();if(module.submit!=submitRef||module.cancel!=cancelRef||oldSubmit.bindings[0].overridePath!=null||oldCancel.bindings[0].overridePath!=null)throw new Exception("original UI bindings/references not restored");
            Debug.Log("[switch-ui-test] PASS: A submits through actual InputSystemUIInputModule to selected Button, B cancels; gameplay South jump unchanged; original references restored");
        }finally{jump.Dispose();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(root);UnityEngine.Object.DestroyImmediate(submitRef);UnityEngine.Object.DestroyImmediate(cancelRef);UnityEngine.Object.DestroyImmediate(old);InputSystem.RemoveDevice(pad);}
    }
}

public sealed class NxMenuCancelSpy:MonoBehaviour,ICancelHandler { public int Calls;public void OnCancel(BaseEventData data){Calls++;data.Use();} }
