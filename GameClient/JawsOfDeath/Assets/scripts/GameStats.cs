using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance { get; private set; }

    [SerializeField] private TMP_Text endText;   // big result text on HUDCanvas

    public int Kills { get; private set; }
    public int Deaths { get; private set; }
    public bool RunEnded { get; private set; }

    private float firstOrbTime = -1f;
    private float bossKillTime = -1f;

    // Scaled time: does not run while the name screen pauses the game.
    private float RunTime => Time.timeSinceLevelLoad;

    private void Awake()
    {
        Instance = this;
        OrbPickup.LoseFire();            // static flag would survive a restart
        if (endText != null) endText.text = "";
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (!RunEnded)
        {
            // Time.timeScale > 0 means the name screen is gone and the game is running.
            if (Time.timeScale > 0f && kb.escapeKey.wasPressedThisFrame) EndRun(false);
        }
        else if (kb.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // ---------- Called by game scripts ----------
    public void AddKill() { if (!RunEnded) Kills++; }
    public void AddDeath() { if (!RunEnded) Deaths++; }
    public void OrbCollected() { if (!RunEnded && firstOrbTime < 0f) firstOrbTime = RunTime; }

    public void BossKilled()
    {
        if (RunEnded) return;
        bossKillTime = RunTime;
        EndRun(true);
    }

    // ---------- End of run ----------
    private void EndRun(bool won)
    {
        RunEnded = true;

        float survival = RunTime;
        float orb = firstOrbTime >= 0f ? firstOrbTime : survival;
        float? boss = won ? bossKillTime : (float?)null;

        Time.timeScale = 0f;

        string header = won ? "YOU ESCAPED THE JAWS OF DEATH" : "RUN ENDED";
        string stats = $"Kills {Kills}    Deaths {Deaths}    Time {survival:0.0}s";
        SetEnd($"{header}\n{stats}\nSaving score...");

        if (ApiClient.Instance == null)
        {
            SetEnd($"{header}\n{stats}\nBackend offline - score not saved\nPress R to play again");
            return;
        }

        ApiClient.Instance.SubmitScore(Kills, Deaths, orb, boss, survival, won, (ok, score) =>
        {
            string result = ok ? $"Score {score} saved" : "Backend offline - score not saved";
            SetEnd($"{header}\n{stats}\n{result}\nPress R to play again");
        });
    }

    private void SetEnd(string text)
    {
        if (endText != null) endText.text = text;
    }
}