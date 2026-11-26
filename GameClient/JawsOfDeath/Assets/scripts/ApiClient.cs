using System;
using System.Collections;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class ApiClient : MonoBehaviour
{
    public static ApiClient Instance { get; private set; }

    [SerializeField] private string baseUrl = "http://localhost:5153";
    [SerializeField] private TMP_Text statusText;   // small message on screen
    [SerializeField] private int timeoutSeconds = 5;

    public int PlayerId { get; private set; } = -1;
    public bool HasPlayer => PlayerId > 0;

    private Coroutine hideRoutine;

    [Serializable] private class PlayerRequest { public string username; }
    [Serializable] private class PlayerResponse { public int id; public string username; }
    [Serializable] private class ScoreResponse { public int score; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (statusText != null) statusText.text = "";
    }

    // ---------- Players ----------
    public void RegisterPlayer(string username)
    {
        StartCoroutine(RegisterPlayerRoutine(username));
    }

    private IEnumerator RegisterPlayerRoutine(string username)
    {
        string json = JsonUtility.ToJson(new PlayerRequest { username = username });

        using (UnityWebRequest req = BuildPost("/api/players", json))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[ApiClient] Register failed ({req.responseCode}): {req.error}");
                ShowStatus("Backend offline - score will not be saved");
                yield break;
            }

            PlayerResponse res = JsonUtility.FromJson<PlayerResponse>(req.downloadHandler.text);
            PlayerId = res.id;
            Debug.Log($"[ApiClient] Registered {res.username} with id {res.id}");
            ShowStatus($"Welcome, {res.username}");
        }
    }

    // ---------- Scores ----------
    // onDone(success, scoreFromServer)
    public void SubmitScore(int kills, int deaths, float timeToFirstOrb, float? timeToBossKill,
                            float survivalTime, bool won, Action<bool, int> onDone)
    {
        StartCoroutine(SubmitScoreRoutine(kills, deaths, timeToFirstOrb, timeToBossKill,
                                          survivalTime, won, onDone));
    }

    private IEnumerator SubmitScoreRoutine(int kills, int deaths, float timeToFirstOrb, float? timeToBossKill,
                                           float survivalTime, bool won, Action<bool, int> onDone)
    {
        if (!HasPlayer)
        {
            Debug.LogWarning("[ApiClient] No player id - score not sent");
            onDone?.Invoke(false, 0);
            yield break;
        }

        // Built by hand so timeToBossKill can be a real JSON null (JsonUtility cannot send null).
        string json = "{"
            + "\"playerId\":" + PlayerId + ","
            + "\"kills\":" + Mathf.Max(0, kills) + ","
            + "\"deaths\":" + Mathf.Max(0, deaths) + ","
            + "\"timeToFirstOrb\":" + F(timeToFirstOrb) + ","
            + "\"timeToBossKill\":" + (timeToBossKill.HasValue ? F(timeToBossKill.Value) : "null") + ","
            + "\"survivalTime\":" + F(survivalTime) + ","
            + "\"won\":" + (won ? "true" : "false")
            + "}";

        using (UnityWebRequest req = BuildPost("/api/scores", json))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[ApiClient] Score failed ({req.responseCode}): {req.error}\n{req.downloadHandler.text}");
                onDone?.Invoke(false, 0);
                yield break;
            }

            ScoreResponse res = JsonUtility.FromJson<ScoreResponse>(req.downloadHandler.text);
            Debug.Log($"[ApiClient] Score saved: {res.score}  ({json})");
            onDone?.Invoke(true, res.score);
        }
    }

    // ---------- Helpers ----------
    private static string F(float v)
    {
        return Mathf.Max(0f, v).ToString("0.###", CultureInfo.InvariantCulture);
    }

    private UnityWebRequest BuildPost(string path, string json)
    {
        var req = new UnityWebRequest(baseUrl + path, "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = timeoutSeconds;
        return req;
    }

    private void ShowStatus(string message)
    {
        if (statusText == null) return;
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        statusText.text = message;
        hideRoutine = StartCoroutine(HideStatusAfter(4f));
    }

    private IEnumerator HideStatusAfter(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        statusText.text = "";
    }
}