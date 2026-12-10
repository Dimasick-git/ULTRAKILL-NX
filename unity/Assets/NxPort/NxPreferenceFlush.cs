using System;
using System.Reflection;
using UnityEngine;

namespace NxPort
{
    // The game's dirty tick runs in FixedUpdate, which stops in the pause menu.
    public sealed class NxPreferenceFlush : MonoBehaviour
    {
        const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        static readonly FieldInfo Dirty = typeof(PrefsManager).GetField("isDirty", PrivateInstance);
        static readonly FieldInfo LocalDirty = typeof(PrefsManager).GetField("isLocalDirty", PrivateInstance);
        static readonly MethodInfo Commit = typeof(PrefsManager).GetMethod("CommitPrefs", PrivateInstance);
        static readonly object[] Global = { false };
        static readonly object[] Local = { true };
        PrefsManager manager;
        float saveAt = float.PositiveInfinity;

        void OnEnable() => PrefsManager.onPrefChanged += Changed;
        void OnDisable() => PrefsManager.onPrefChanged -= Changed;

        void Changed(string key, object value)
        {
            manager = MonoSingleton<PrefsManager>.Instance;
            if (float.IsPositiveInfinity(saveAt)) saveAt = Time.unscaledTime + 0.35f;
        }

        void Update()
        {
            if (Time.unscaledTime >= saveAt) SavePending();
        }

        void OnApplicationPause(bool paused) { if (paused) SavePending(); }
        void OnApplicationFocus(bool focused) { if (!focused) SavePending(); }

        void SavePending()
        {
            if (float.IsPositiveInfinity(saveAt)) return;
            saveAt = float.PositiveInfinity;
            if (!manager) return;
            try { Flush(manager); }
            catch (Exception error)
            {
                saveAt = Time.unscaledTime + 3f;
                NxBridge.Log("[prefs] managed flush failed: " + error.GetBaseException().Message);
            }
        }

        internal static void Flush(PrefsManager prefs)
        {
            Save(prefs, Dirty, Global);
            Save(prefs, LocalDirty, Local);
        }

        static void Save(PrefsManager prefs, FieldInfo dirty, object[] arguments)
        {
            if (!(bool)dirty.GetValue(prefs)) return;
            Commit.Invoke(prefs, arguments);
            dirty.SetValue(prefs, false);
        }
    }
}
