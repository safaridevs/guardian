using System;

namespace Guardian.Shared;

public static class AppPaths
{
    public static string BaseDir =>
        System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "GuardianDNS");

    public static string PolicyPath => System.IO.Path.Combine(BaseDir, "policy.json");
    public static string LogPath => System.IO.Path.Combine(BaseDir, "activity.log");
}