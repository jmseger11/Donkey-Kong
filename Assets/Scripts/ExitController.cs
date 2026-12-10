using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using TMPro;

public class ExitController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text currentStatsText;
    public TMP_Text leaderboardBody;

    private const string UPDATE_URL_HTTP = "http://104.129.130.168/updateDonkeyKong.php";
    private const string UPDATE_URL_HTTPS = "https://104-129-130-168.us-tx-cloud-xip.com/updateDonkeyKong.php";
    private const string GET_URL_HTTP = "http://104.129.130.168/getDonkeyKong.php";
    private const string GET_URL_HTTPS = "https://104-129-130-168.us-tx-cloud-xip.com/getDonkeyKong.php";

    private void Start()
    {
        int finalScore = GameManager.Instance != null ? GameManager.Instance.score : 0;
        int rawLevel = GameManager.Instance != null ? GameManager.Instance.level : 1;
        int finalLevel = Mathf.Clamp(rawLevel, 1, 2);
        float finalTime = GameSettings.PlayTime;
        string playerName = string.IsNullOrWhiteSpace(GameSettings.PlayerName) ? "Player" : GameSettings.PlayerName.Trim();

        if (currentStatsText != null)
        {
            currentStatsText.text = $"Your Game — Player: {playerName}  |  Score: {finalScore}  |  Level: {finalLevel}  |  Time: {finalTime.ToString("F2", CultureInfo.InvariantCulture)}s";
        }

        StartCoroutine(SubmitAndFetchScores(playerName, finalLevel, finalScore, finalTime));
    }

    private IEnumerator SubmitAndFetchScores(string playerName, int level, int score, float time)
    {
        string encodedName = UnityWebRequest.EscapeURL(playerName);
        string formattedTime = time.ToString("F2", CultureInfo.InvariantCulture);
        string query = $"name={encodedName}&level={level}&points={score}&score={score}&time={formattedTime}";

        string urlHttps = $"{UPDATE_URL_HTTPS}?{query}";
        using (UnityWebRequest reqHttps = UnityWebRequest.Get(urlHttps))
        {
            reqHttps.certificateHandler = new AcceptAllCertificates();
            yield return reqHttps.SendWebRequest();

            if (reqHttps.result != UnityWebRequest.Result.Success)
            {
                string urlHttp = $"{UPDATE_URL_HTTP}?{query}";
                using (UnityWebRequest reqHttp = UnityWebRequest.Get(urlHttp))
                {
                    yield return reqHttp.SendWebRequest();
                }
            }
        }

        using (UnityWebRequest getHttps = UnityWebRequest.Get(GET_URL_HTTPS))
        {
            getHttps.certificateHandler = new AcceptAllCertificates();
            yield return getHttps.SendWebRequest();

            if (getHttps.result == UnityWebRequest.Result.Success)
            {
                FormatLeaderboard(getHttps.downloadHandler.text.Trim());
            }
            else
            {
                using (UnityWebRequest getHttp = UnityWebRequest.Get(GET_URL_HTTP))
                {
                    yield return getHttp.SendWebRequest();
                    if (getHttp.result == UnityWebRequest.Result.Success)
                    {
                        FormatLeaderboard(getHttp.downloadHandler.text.Trim());
                    }
                    else if (leaderboardBody != null)
                    {
                        leaderboardBody.text = "Unable to reach leaderboard server.\n" + getHttp.error;
                    }
                }
            }
        }
    }

    private void FormatLeaderboard(string rawData)
    {
        if (leaderboardBody == null) return;

        if (string.IsNullOrWhiteSpace(rawData))
        {
            leaderboardBody.text = "No scores recorded yet.";
            return;
        }

        string cleaned = rawData
            .Replace("<br>", "\n")
            .Replace("<br/>", "\n")
            .Replace("<br />", "\n")
            .Replace("</tr>", "\n")
            .Replace("</td>", "  |  ")
            .Replace("<td>", "");

        cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, "<.*?>", string.Empty);

        string[] lines = cleaned.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        int count = Mathf.Min(lines.Length, 10);
        for (int i = 0; i < count; i++)
        {
            string line = lines[i].Trim();
            if (!string.IsNullOrEmpty(line))
            {
                sb.AppendLine($"{i + 1}. {line}");
            }
        }

        leaderboardBody.text = sb.ToString();
    }

    public void PlayAgain()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetForReplay();
        }
        SceneManager.LoadScene("Intro");
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private class AcceptAllCertificates : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData) => true;
    }
}