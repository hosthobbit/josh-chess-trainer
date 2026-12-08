#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace Kingsfall.EditorTools
{
    /// <summary>
    /// Gradle project tweaks for Google Play: lets the app see the phone's text-to-speech engine
    /// (Android 11+ package visibility) so Master Aldric can speak.
    /// </summary>
    public class AndroidPostBuild : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;

        const string AndroidNs = "http://schemas.android.com/apk/res/android";

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
            var doc = new XmlDocument();
            doc.Load(manifestPath);
            var manifest = doc.DocumentElement;
            if (manifest.SelectSingleNode("queries/intent/action[@*[local-name()='name']='android.intent.action.TTS_SERVICE']") == null)
            {
                var queries = doc.CreateElement("queries");
                var intent = doc.CreateElement("intent");
                var action = doc.CreateElement("action");
                action.SetAttribute("name", AndroidNs, "android.intent.action.TTS_SERVICE");
                intent.AppendChild(action);
                queries.AppendChild(intent);
                manifest.AppendChild(queries);
            }
            doc.Save(manifestPath);
        }
    }
}
#endif
