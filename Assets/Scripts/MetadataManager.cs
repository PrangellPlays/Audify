using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class MetadataManager : MonoBehaviour
{
    public Text titleText;
    public Text artistText;
    public Text sourceText;

    private string currentSongJsonPath;

    private void OnEnable()
    {
        MetadataEditorUI.OnMetadataUpdated += OnMetadataChanged;
    }

    private void OnDisable()
    {
        MetadataEditorUI.OnMetadataUpdated -= OnMetadataChanged;
    }

    public void ShowSong(string filePath)
    {
        string fileName = Path.GetFileNameWithoutExtension(filePath);
        currentSongJsonPath = Path.Combine(Application.streamingAssetsPath, "metadata", fileName + ".json");
        
        if (!File.Exists(currentSongJsonPath))
        {
            SongMetadata newMetadata = new SongMetadata(
                filePath,
                Path.GetFileNameWithoutExtension(filePath), // use file name as title
                "Unknown Artist",
                "Local"
            );

            string json = JsonUtility.ToJson(newMetadata, true);
            File.WriteAllText(currentSongJsonPath, json);
            Debug.Log("Created new metadata file: " + currentSongJsonPath);
            
            Object.FindFirstObjectByType<MetadataEditorUI>()?.PopulateFileList();

        }

        LoadAndDisplay(currentSongJsonPath);
    }

    private void LoadAndDisplay(string jsonPath)
    {
        if (!File.Exists(jsonPath)) return;

        string json = File.ReadAllText(jsonPath);
        SongMetadata metadata = JsonUtility.FromJson<SongMetadata>(json);

        titleText.text = $"Title: {metadata.title}";
        artistText.text = $"Artist: {metadata.artist}";
        sourceText.text = $"Source: {metadata.source}";
    }

    private void OnMetadataChanged(string updatedJsonPath)
    {
        if (updatedJsonPath == currentSongJsonPath)
        {
            Debug.Log("Refreshing Now Playing metadata due to editor change.");
            LoadAndDisplay(currentSongJsonPath);
        }
    }
}
