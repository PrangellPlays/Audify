using System.Collections;
using UnityEngine;
using System.IO;
using UnityEngine.Networking;

public class AudioMetadataReader : MonoBehaviour
{
    public AudioSource audioSource;
    public MetadataManager metadataManager;

    public void LoadAudioFile(string filePath)
    {
        StartCoroutine(LoadAudioCoroutine(filePath));
    }

    private IEnumerator LoadAudioCoroutine(string filePath)
    {
        string url = "file://" + filePath;
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.UNKNOWN))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError(www.error);
            }
            else
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                audioSource.clip = clip;
                audioSource.Play();

                metadataManager.ShowSong(filePath);
            }
        }
    }
}
