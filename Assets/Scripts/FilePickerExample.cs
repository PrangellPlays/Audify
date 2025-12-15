using UnityEngine;
using SFB;

public class FilePickerExample : MonoBehaviour
{
    public AudioMetadataReader reader;

    public void PickAudioFile()
    {
        var extensions = new[] {
            new ExtensionFilter("Audio Files", "mp3", "wav", "ogg"),
            new ExtensionFilter("All Files", "*"),
        };

        StandaloneFileBrowser.OpenFilePanelAsync("Select a music file", "", extensions, false, (string[] paths) =>
        {
            if (paths.Length > 0)
            {
                reader.LoadAudioFile(paths[0]);
            }
        });
    }
}
