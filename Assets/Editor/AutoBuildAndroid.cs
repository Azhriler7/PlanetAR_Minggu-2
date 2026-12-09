using UnityEditor;

public class AutoBuildAndroid
{
    public static void BuildAPK()
    {
        string[] scenes = {
            "Assets/Scenes/Minggu-3-VideoAr.unity",
            "Assets/Scenes/Minggu-3-Markerless.unity"
        };

        BuildPipeline.BuildPlayer(
            scenes,
            "BuildAPK/PlanetAR.apk",
            BuildTarget.Android,
            BuildOptions.None
        );
    }
}