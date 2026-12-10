public static class NxSoloReleaseCheck
{
    public static void Export()
    {
        NxTouchCheck.Run();
        NxMenuInputChecks.Run();
        NxPreferenceFlushCheck.Run();
        NxSettingsCheck.Export();
    }
}
