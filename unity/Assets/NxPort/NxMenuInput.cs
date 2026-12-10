using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
namespace NxPort {
    // Keep the game's original UI actions/references: menus which read those
    // actions directly must agree with EventSystem. Gameplay maps are untouched.
    public sealed class NxMenuInput:MonoBehaviour {
        sealed class Binding {internal InputAction Action;internal int Index;internal InputBinding Previous;internal string Path;internal bool Added;}
        readonly List<Binding> bindings=new List<Binding>();
        InputSystemUIInputModule target;InputActionReference submit,cancel;float next;
        static List<InputAction> Pause(IEnumerable<InputActionMap> maps){
            var active=new List<InputAction>();var seen=new HashSet<InputActionMap>();
            foreach(var map in maps)if(map!=null&&seen.Add(map)){foreach(var action in map.actions)if(action.enabled)active.Add(action);map.Disable();}
            return active;
        }
        static void Resume(List<InputAction> active){foreach(var action in active)action.Enable();}
        void Override(InputAction action,string path,string keyboard){
            if(action==null)return;bool enabled=action.enabled,generic=false,found=false,hasKeyboard=false;
            if(enabled)action.Disable();
            int count=action.bindings.Count;
            for(int i=0;i<count;i++){
                var binding=action.bindings[i];string original=binding.path??"";
                hasKeyboard|=original.IndexOf("Keyboard",StringComparison.OrdinalIgnoreCase)>=0;
                if(binding.isComposite||binding.isPartOfComposite)continue;
                bool usage=original.IndexOf("{Submit}",StringComparison.OrdinalIgnoreCase)>=0||original.IndexOf("{Cancel}",StringComparison.OrdinalIgnoreCase)>=0;
                if(!usage&&original.IndexOf("Gamepad",StringComparison.OrdinalIgnoreCase)<0)continue;
                bindings.Add(new Binding{Action=action,Index=i,Previous=binding,Path=path});
                action.ApplyBindingOverride(i,path);generic|=usage;found=true;
            }
            if(!found){int i=action.bindings.Count;action.AddBinding(path);bindings.Add(new Binding{Action=action,Index=i,Path=path,Added=true});}
            if(generic&&!hasKeyboard){int i=action.bindings.Count;action.AddBinding(keyboard);bindings.Add(new Binding{Action=action,Index=i,Path=keyboard,Added=true});}
            if(enabled)action.Enable();
        }
        internal void Bind(InputSystemUIInputModule module){
            if(target==module&&submit==module.submit&&cancel==module.cancel&&bindings.Count!=0)return;
            Restore();if(!module)return;target=module;submit=module.submit;cancel=module.cancel;
            var active=Pause(new[]{submit?submit.action?.actionMap:null,cancel?cancel.action?.actionMap:null});
            try{
                Override(submit?submit.action:null,"<NxSwitchGamepad>/buttonEast","<Keyboard>/enter");
                Override(cancel?cancel.action:null,"<NxSwitchGamepad>/buttonSouth","<Keyboard>/escape");
            }finally{Resume(active);}
            NxBridge.Log("[ui-input] original UI actions: physical A confirms, B returns; gameplay maps retained");
        }
        void Update(){
            if(Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;
            if(target&&target.isActiveAndEnabled&&target.submit==submit&&target.cancel==cancel)return;
            var module=FindObjectOfType<InputSystemUIInputModule>();if(module)Bind(module);
        }
        internal void Restore(){
            var maps=new List<InputActionMap>();foreach(var binding in bindings)maps.Add(binding.Action.actionMap);var active=Pause(maps);
            try{
            for(int i=bindings.Count-1;i>=0;i--){var b=bindings[i];if(b.Index>=b.Action.bindings.Count)continue;
                var current=b.Action.bindings[b.Index];
                if(b.Added){if(current.path==b.Path)b.Action.ChangeBinding(b.Index).Erase();}
                else if(current.overridePath==b.Path)b.Action.ApplyBindingOverride(b.Index,b.Previous);
            }
            }finally{Resume(active);}
            bindings.Clear();target=null;submit=cancel=null;
        }
        void OnDisable(){Restore();}
    }
}
