using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using NxPort;
using UnityEngine;

public static class NxPreferenceFlushCheck
{
    public static void Run()
    {
        var prefs = (PrefsManager)FormatterServices.GetUninitializedObject(typeof(PrefsManager));
        const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var dirty = typeof(PrefsManager).GetField("isDirty", Flags);
        var localDirty = typeof(PrefsManager).GetField("isLocalDirty", Flags);
        string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "Prefs.json");
        var localFile = Path.Combine(folder, "LocalPrefs.json");
        try
        {
            using (var global = new FileStream(file, FileMode.CreateNew))
            using (var local = new FileStream(localFile, FileMode.CreateNew))
            {
                typeof(PrefsManager).GetField("prefsStream", Flags).SetValue(prefs, global);
                typeof(PrefsManager).GetField("localPrefsStream", Flags).SetValue(prefs, local);
                prefs.prefMap = new Dictionary<string, object> { ["weapon.revolver.order"] = "2314", ["existing"] = true };
                prefs.localPrefMap = new Dictionary<string, object> { ["vSync"] = false };
                dirty.SetValue(prefs, true);
                localDirty.SetValue(prefs, true);
                NxPreferenceFlush.Flush(prefs);
                if ((bool)dirty.GetValue(prefs) || (bool)localDirty.GetValue(prefs))
                    throw new InvalidOperationException("Dirty flags remain after commit");
            }
            string data = File.ReadAllText(file);
            if (!data.Contains("2314") || !data.Contains("existing") || !File.ReadAllText(localFile).Contains("vSync"))
                throw new InvalidOperationException("Global/local settings were not written");
            Debug.Log("[nx-prefs-flush] PASS: native JSON commit saves weapon order and existing global/local preferences");
        }
        finally { File.Delete(file); File.Delete(localFile); Directory.Delete(folder); }
    }
}
