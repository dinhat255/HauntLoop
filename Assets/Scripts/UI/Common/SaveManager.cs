using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public int score;
    public string time;
}

public class ScoreList
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public class SaveManager : MonoBehaviour
{
    public const string HighScoresKey = "HighScores";
    private const int MaxEntries = 5;

    public static SaveManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }
        transform.SetParent(null);
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SaveScore(int score, string time)
    {
        var list = GetScoreList();
        list.entries.Add(new ScoreEntry { score = score, time = time });
        list.entries.Sort((a, b) => b.score.CompareTo(a.score));
        if (list.entries.Count > MaxEntries) list.entries.RemoveAt(MaxEntries);
        PlayerPrefs.SetString(HighScoresKey, JsonUtility.ToJson(list));
        PlayerPrefs.Save();
    }

    public List<ScoreEntry> GetHighScores()
    {
        return GetScoreList().entries;
    }

    private ScoreList GetScoreList()
    {
        string json = PlayerPrefs.GetString(HighScoresKey, "");
        return json == "" ? new ScoreList() : JsonUtility.FromJson<ScoreList>(json);
    }
}
