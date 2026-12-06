#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace Kingsfall.EditorTools
{
    /// <summary>Xcode project tweaks: export compliance, Swift for the StoreKit plugin, StoreKit framework.</summary>
    public static class IOSPostBuild
    {
        [PostProcessBuild(100)]
        public static void After(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            var plistPath = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.root.SetString("CFBundleDisplayName", "Josh's Chess");
            plist.WriteToFile(plistPath);

            var projPath = PBXProject.GetPBXProjectPath(path);
            var proj = new PBXProject();
            proj.ReadFromFile(projPath);
            var fw = proj.GetUnityFrameworkTargetGuid();
            var main = proj.GetUnityMainTargetGuid();
            proj.AddFrameworkToProject(fw, "StoreKit.framework", false);
            proj.SetBuildProperty(fw, "SWIFT_VERSION", "5.0");
            proj.SetBuildProperty(main, "SWIFT_VERSION", "5.0");
            proj.SetBuildProperty(main, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
            proj.SetBuildProperty(fw, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
            proj.SetBuildProperty(main, "ENABLE_BITCODE", "NO");
            proj.SetBuildProperty(fw, "ENABLE_BITCODE", "NO");
            proj.WriteToFile(projPath);

            var caps = new ProjectCapabilityManager(projPath, "Unity-iPhone/app.entitlements", null, main);
            caps.AddInAppPurchase();
            caps.WriteToFile();
        }
    }
}
#endif
