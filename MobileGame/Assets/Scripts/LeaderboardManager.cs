using System.Collections.Generic;
using UnityEngine;
// リーダーボードの個別ランキングデータを表す構造体
[System.Serializable]
public struct LeaderboardEntry
{
    public string name;  // プレイヤーのイニシャル (3文字)
    public int score;    // スコア値
    public string date;  // プレイ日付 (yyyy/MM/dd)
}
// PlayerPrefsを用いたローカルハイスコアランキング（TOP 5）のセーブ・ロード・管理を行うクラス
public static class LeaderboardManager
{
    private const int LeaderboardLimit = 5;
    private const string NameKeyPrefix = "Leaderboard_Name_";
    private const string ScoreKeyPrefix = "Leaderboard_Score_";
    private const string DateKeyPrefix = "Leaderboard_Date_";
    // PlayerPrefsから現在のTOP 5ランキングを取得してリストとして返します。
    public static List<LeaderboardEntry> GetTopScores()
    {
        List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

        for (int i = 0; i < LeaderboardLimit; i++)
        {
            if (PlayerPrefs.HasKey(ScoreKeyPrefix + i))
            {
                LeaderboardEntry entry = new LeaderboardEntry
                {
                    name = PlayerPrefs.GetString(NameKeyPrefix + i, "---"),
                    score = PlayerPrefs.GetInt(ScoreKeyPrefix + i, 0),
                    date = PlayerPrefs.GetString(DateKeyPrefix + i, "--/--/--")
                };
                entries.Add(entry);
            }
        }
        return entries;
    }
    // プレイ結果スコアがリーダーボードのTOP 5に入るハイスコアであるかを判定します。
    public static bool IsHighScore(int score)
    {
        if (score <= 0) return false;

        List<LeaderboardEntry> currentEntries = GetTopScores();
        
        // 登録数が5件未満なら常にハイスコア
        if (currentEntries.Count < LeaderboardLimit)
        {
            return true;
        }

        // 最下位（5位）のスコアを上回っているかチェック
        return score > currentEntries[currentEntries.Count - 1].score;
    }
    // 新しいスコアを追加し、ソートした上でTOP 5をPlayerPrefsに永続化保存します。
    public static void AddScore(string name, int score)
    {
        List<LeaderboardEntry> entries = GetTopScores();

        LeaderboardEntry newEntry = new LeaderboardEntry
        {
            name = string.IsNullOrEmpty(name) ? "AAA" : name.ToUpper(),
            score = score,
            date = System.DateTime.Now.ToString("yyyy/MM/dd")
        };

        entries.Add(newEntry);

        // スコアの降順に並び替え
        entries.Sort((a, b) => b.score.CompareTo(a.score));

        // 6位以下のデータを切り捨て
        if (entries.Count > LeaderboardLimit)
        {
            entries.RemoveRange(LeaderboardLimit, entries.Count - LeaderboardLimit);
        }

        // データを保存
        for (int i = 0; i < entries.Count; i++)
        {
            PlayerPrefs.SetString(NameKeyPrefix + i, entries[i].name);
            PlayerPrefs.SetInt(ScoreKeyPrefix + i, entries[i].score);
            PlayerPrefs.SetString(DateKeyPrefix + i, entries[i].date);
        }

        // 余分なキーをクリーンアップ
        for (int i = entries.Count; i < LeaderboardLimit; i++)
        {
            PlayerPrefs.DeleteKey(NameKeyPrefix + i);
            PlayerPrefs.DeleteKey(ScoreKeyPrefix + i);
            PlayerPrefs.DeleteKey(DateKeyPrefix + i);
        }

        PlayerPrefs.Save();
    }
}
