// NxPortBootstrap.cs -- РїРѕРґРЅРёРјР°РµС‚ СЃР»РѕР№ РїРѕСЂС‚Р° РїСЂРё СЃС‚Р°СЂС‚Рµ РёРіСЂС‹.
//
// РЎСЂР°Р±Р°С‚С‹РІР°РµС‚ С‚РѕР»СЊРєРѕ РЅР° РЎРІРёС‚С‡Рµ (РµСЃС‚СЊ nxbridge РѕС‚ Р·Р°РіСЂСѓР·С‡РёРєР° ultrakill_nx). РќР°
// РџРљ Рё РѕР±С‹С‡РЅРѕРј Android РЅРёС‡РµРіРѕ РЅРµ РґРµР»Р°РµС‚, С‚Р°Рє С‡С‚Рѕ СЌС‚РѕС‚ Р¶Рµ РїСЂРѕРµРєС‚ СЃРѕР±РёСЂР°РµС‚СЃСЏ Рё
// Р·Р°РїСѓСЃРєР°РµС‚СЃСЏ РєР°Рє СЂР°РЅСЊС€Рµ.

using UnityEngine;

namespace NxPort
{
    public static class NxPortBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (!NxBridge.Available) return;

            var go = new GameObject("NxPort");
            go.hideFlags = HideFlags.HideAndDontSave;   // СЃРјРµРЅР° СЃС†РµРЅС‹ РµРіРѕ РЅРµ СѓРЅРёС‡С‚РѕР¶РёС‚
            Object.DontDestroyOnLoad(go);
            go.AddComponent<NxPerformance>();
            go.AddComponent<NxSpawnWarmup>();
            go.AddComponent<NxFrameTimings>();
            go.AddComponent<NxLoopTimings>();
            go.AddComponent<NxGamepad>();
            go.AddComponent<NxMenuInput>();
            go.AddComponent<NxTouch>();
            go.AddComponent<NxSoftKeyboard>();
            go.AddComponent<NxPortSettings>();
            go.AddComponent<NxPreferenceFlush>();
            go.AddComponent<NxLoadingBoost>();
            go.AddComponent<NxVideoManager>();
            go.AddComponent<NxWeaponSlots>();
            go.AddComponent<NxFsr>();
            go.AddComponent<NxGyroAim>();
            go.AddComponent<NxLocalization>();

            NxBridge.Log($"СЃР»РѕР№ РїРѕСЂС‚Р° РїРѕРґРЅСЏС‚: gyro={NxBridge.ConfigInt("gyro")} " +
                         $"sens={NxBridge.ConfigFloat("gyro_sens"):0.00}");
        }
    }
}
