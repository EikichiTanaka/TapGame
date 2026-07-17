using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// リーダーボードの個別ランキングデータを表す構造体
/// </summary>
[System.Serializable]
public struct LeaderboardEntry
{
    /// <summary>
    /// プレイヤーのイニシャル
    /// </summary>
    public string Name;

    /// <summary>
    /// スコア値
    /// </summary>
    public int Score;

    /// <summary>
    /// プレイ日付
    /// </summary>
    public string Date;
}

/// <summary>
/// PlayerPrefsを用いたローカルハイスコアランキングのセーブ・ロード・管理を行うクラス
/// </summary>
public static class LeaderboardManager
{
    private const int LeaderboardLimit = 5;
    private const string NameKeyPrefix = "Leaderboard_Name_";
    private const string ScoreKeyPrefix = "Leaderboard_Score_";
    private const string DateKeyPrefix = "Leaderboard_Date_";
    private const string DefaultName = "---";
    private const string DefaultDate = "--/--/--";
    private const int DefaultScore = 0;
    private const string FallbackName = "AAA";
    private const string DateFormat = "yyyy/MM/dd";

    /// <summary>
    /// PlayerPrefsから現在のランキングを取得してリストとして返します
    /// </summary>
    /// <returns>ランキングエントリのリスト</returns>
    public static List<LeaderboardEntry> GetTopScores()
    {
        // ランキングのリストを初期化
        List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

        // 保存されているスコアを読み込んでリストに追加
        for (int i = 0; i < LeaderboardLimit; i++)
        {
            if (PlayerPrefs.HasKey(ScoreKeyPrefix + i))
            {
                LeaderboardEntry entry = new LeaderboardEntry
                {
                    Name = PlayerPrefs.GetString(NameKeyPrefix + i, DefaultName),
                    Score = PlayerPrefs.GetInt(ScoreKeyPrefix + i, DefaultScore),
                    Date = PlayerPrefs.GetString(DateKeyPrefix + i, DefaultDate)
                };
                entries.Add(entry);
            }
        }
        return entries;
    }

    /// <summary>
    /// プレイ結果スコアがリーダーボードに入るハイスコアであるかを判定します
    /// </summary>
    /// <param name="score">判定するスコア</param>
    /// <returns>ハイスコアならtrueを返します</returns>
    public static bool IsHighScore(int score)
    {
        // スコアが無効な場合はランクインしない
        if (score <= DefaultScore) return false;

        List<LeaderboardEntry> currentEntries = GetTopScores();
        
        // 登録数が制限未満なら常にハイスコアとする
        if (currentEntries.Count < LeaderboardLimit)
        {
            return true;
        }

        // 最下位のスコアを上回っているかチェック
        return score > currentEntries[currentEntries.Count - 1].Score;
    }

    /// <summary>
    /// 新しいスコアを追加し、ソートした上でPlayerPrefsに永続化保存します
    /// </summary>
    /// <param name="name">プレイヤー名</param>
    /// <param name="score">スコア</param>
    public static void AddScore(string name, int score)
    {
        List<LeaderboardEntry> entries = GetTopScores();

        // 新しいエントリを作成
        LeaderboardEntry newEntry = new LeaderboardEntry
        {
            Name = string.IsNullOrEmpty(name) ? FallbackName : name.ToUpper(),
            Score = score,
            Date = System.DateTime.Now.ToString(DateFormat)
        };

        entries.Add(newEntry);

        // スコアの降順に並び替え
        entries.Sort((a, b) => b.Score.CompareTo(a.Score));

        // 制限件数を超えるデータを切り捨て
        if (entries.Count > LeaderboardLimit)
        {
            entries.RemoveRange(LeaderboardLimit, entries.Count - LeaderboardLimit);
        }

        // データを保存
        for (int i = 0; i < entries.Count; i++)
        {
            PlayerPrefs.SetString(NameKeyPrefix + i, entries[i].Name);
            PlayerPrefs.SetInt(ScoreKeyPrefix + i, entries[i].Score);
            PlayerPrefs.SetString(DateKeyPrefix + i, entries[i].Date);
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
