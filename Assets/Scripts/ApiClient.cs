using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient : MonoBehaviour
{
    public string baseUrl = "http://localhost:8080";
    public int timeout = 5;

    public IEnumerator Get(string path, Action<string> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(baseUrl + path))
        {
            request.timeout = timeout;
            request.SetRequestHeader("Accept", "application/json");
            yield return request.SendWebRequest();
            Finish(request, onSuccess, onError);
        }
    }

    public IEnumerator Post(string path, string json, Action<string> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest request = new UnityWebRequest(baseUrl + path, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = timeout;
            yield return request.SendWebRequest();
            Finish(request, onSuccess, onError);
        }
    }

    void Finish(UnityWebRequest request, Action<string> onSuccess, Action<string> onError)
    {
        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log(request.method + " " + request.url + " -> " + request.responseCode);
            onSuccess(request.downloadHandler.text);
            return;
        }

        string error;
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            error = "немає з'єднання з сервером";
        }
        else if (request.result == UnityWebRequest.Result.ProtocolError)
        {
            error = "сервер повернув код " + request.responseCode;
        }
        else
        {
            error = "помилка обробки даних";
        }
        Debug.LogWarning(request.method + " " + request.url + " -> " + error + " (" + request.error + ")");
        onError(error);
    }
}
