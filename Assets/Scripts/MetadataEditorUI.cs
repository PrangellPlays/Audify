using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections.Generic;
using UnityEngine.Networking;

public class MetadataEditorUI : MonoBehaviour
{
    public Transform listContainer; // e.g. Content of a ScrollView
    public GameObject fileButtonPrefab; // a UI Button prefab for listing files

    public InputField titleInput;
    public InputField artistInput;
    public InputField sourceInput;
    public Button saveButton;

    public AudioSource audioSource;
    
    private string metadataFolder;
    private string currentJsonPath;
    private SongMetadata currentMetadata;
    
    public delegate void MetadataUpdatedHandler(string jsonPath);
    public static event MetadataUpdatedHandler OnMetadataUpdated;

    private void Start()
    {
        metadataFolder = Path.Combine(Application.streamingAssetsPath, "metadata");
        Directory.CreateDirectory(metadataFolder);
        PopulateFileList();
        saveButton.onClick.AddListener(SaveMetadata);
    }

    public void PopulateFileList()
    {
        foreach (Transform child in listContainer)
            Destroy(child.gameObject);

        string[] files = Directory.GetFiles(metadataFolder, "*.json");

        foreach (string path in files)
        {
            string fileName = Path.GetFileNameWithoutExtension(path);
            GameObject buttonObj = Instantiate(fileButtonPrefab, listContainer);
            buttonObj.GetComponentInChildren<Text>().text = fileName;

            Button btn = buttonObj.GetComponent<Button>();
            string filePathCopy = path; // capture for lambda
            btn.onClick.AddListener(() => LoadMetadata(filePathCopy));
            
            Transform playButtonTransform = buttonObj.transform.Find("PlayButton");
            if (playButtonTransform != null)
            {
                Button playButton = playButtonTransform.GetComponent<Button>();
                if (playButton != null)
                {
                    string songNameCopy = fileName;
                    playButton.onClick.AddListener(() => PlaySong(filePathCopy));
                }
            }
        }
    }

    public void LoadMetadata(string jsonPath)
    {
        if (!File.Exists(jsonPath)) return;

        string json = File.ReadAllText(jsonPath);
        currentMetadata = JsonUtility.FromJson<SongMetadata>(json);
        currentJsonPath = jsonPath;

        titleInput.text = currentMetadata.title;
        artistInput.text = currentMetadata.artist;
        sourceInput.text = currentMetadata.source;
    }

    public void SaveMetadata()
    {
        if (currentMetadata == null || string.IsNullOrEmpty(currentJsonPath))
            return;

        currentMetadata.title = titleInput.text;
        currentMetadata.artist = artistInput.text;
        currentMetadata.source = sourceInput.text;

        string json = JsonUtility.ToJson(currentMetadata, true);
        File.WriteAllText(currentJsonPath, json);

        Debug.Log("Metadata saved for: " + currentMetadata.title);
        
        OnMetadataUpdated?.Invoke(currentJsonPath);
    }
    
    private void PlaySong(string jsonPath)
    {
        if (!File.Exists(jsonPath)) return;

        string json = File.ReadAllText(jsonPath);
        SongMetadata metadata = JsonUtility.FromJson<SongMetadata>(json);

        if (!string.IsNullOrEmpty(metadata.filePath) && File.Exists(metadata.filePath))
        {
            StartCoroutine(LoadAndPlayAudio(metadata.filePath));
        }
        else
        {
            Debug.LogWarning("Invalid or missing audio file path in metadata: " + metadata.filePath);
        }
    }

    private IEnumerator LoadAndPlayAudio(string path)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip("file://" + path, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error loading audio: " + www.error);
            }
            else
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                audioSource.Stop();
                audioSource.clip = clip;
                audioSource.Play();
            }
        }
    }
}
