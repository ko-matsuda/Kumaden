using UnityEngine;

public enum Difficulty
{
    Easy,
    Normal,
    Hard
}

[System.Serializable]
public class DifficultySettings
{
    [Header("Judge Timing (seconds)")]
    public float perfectWindow = 0.10f;
    public float goodWindow = 0.20f;
    
    [Header("Speed")]
    [Range(0.5f, 2.0f)]
    public float speedMultiplier = 1.0f;
    
    [Header("Note Density")]
    [Range(0.5f, 2.0f)]
    public float noteDensity = 1.0f;
    
    [Header("Display Name")]
    public string displayName = "Normal";
}

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }
    
    [Header("Stage System")]
    private const int MAX_STAGES = 6;
    [SerializeField] private int currentStage = 0;
    
    [Header("Current Difficulty")]
    [SerializeField] private Difficulty currentDifficulty = Difficulty.Easy;
    
    [Header("Difficulty Settings")]
    [SerializeField] private DifficultySettings easySettings = new DifficultySettings
    {
        perfectWindow = 0.375f,
        goodWindow = 0.75f,
        speedMultiplier = 2.0f,
        noteDensity = 1.0f,
        displayName = "Easy"
    };
    
    [SerializeField] private DifficultySettings normalSettings = new DifficultySettings
    {
        perfectWindow = 0.375f,
        goodWindow = 0.75f,
        speedMultiplier = 2.0f,
        noteDensity = 1.0f,
        displayName = "Normal"
    };
    
    [SerializeField] private DifficultySettings hardSettings = new DifficultySettings
    {
        perfectWindow = 0.375f,
        goodWindow = 0.75f,
        speedMultiplier = 2.5f,
        noteDensity = 1.0f,
        displayName = "Hard"
    };

    private const string STAGE_PREF_KEY = "CurrentStage";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        easySettings.speedMultiplier = 2.0f;
        DontDestroyOnLoad(gameObject);

#if UNITY_EDITOR
        int debugStageRaw = PlayerPrefs.GetInt("DebugStartStage", 0);
        if (debugStageRaw > 0)
        {
            PlayerPrefs.DeleteKey("DebugStartStage");
            PlayerPrefs.Save();
            int debugStage = debugStageRaw - 1;
            Debug.Log($"[DifficultyManager] DebugPlay: Stage {debugStage} からスタート");
            SetStage(debugStage);
            return;
        }
        // 旧キー互換
        int debugRound = PlayerPrefs.GetInt("DebugStartRound", 0);
        if (debugRound > 0)
        {
            PlayerPrefs.DeleteKey("DebugStartRound");
            PlayerPrefs.Save();
            int debugStage = (Mathf.Clamp(debugRound, 1, 3) - 1) * 2;
            Debug.Log($"[DifficultyManager] DebugPlay(legacy): Stage {debugStage} からスタート");
            SetStage(debugStage);
            return;
        }
#endif

        int savedStage;
        if (PlayerPrefs.HasKey(STAGE_PREF_KEY))
        {
            savedStage = PlayerPrefs.GetInt(STAGE_PREF_KEY, 0);
        }
        else if (PlayerPrefs.HasKey("CurrentRound"))
        {
            int oldRound = PlayerPrefs.GetInt("CurrentRound", 1);
            savedStage = (Mathf.Clamp(oldRound, 1, 3) - 1) * 2;
            PlayerPrefs.DeleteKey("CurrentRound");
            Debug.Log($"[DifficultyManager] Migrated CurrentRound={oldRound} -> Stage={savedStage}");
        }
        else
        {
            savedStage = 0;
        }

        SetStage(savedStage);
        Debug.Log($"[DifficultyManager] Restored stage={savedStage} from PlayerPrefs");
    }
    
    public DifficultySettings GetCurrentSettings()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:   return easySettings;
            case Difficulty.Normal: return normalSettings;
            case Difficulty.Hard:   return hardSettings;
            default:                return normalSettings;
        }
    }
    
    public void SetDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;
        Debug.Log($"[DifficultyManager] Difficulty changed to: {difficulty}");
        ApplyDifficultyToAll();
    }
    
    public Difficulty GetCurrentDifficulty()
    {
        return currentDifficulty;
    }

    /// <summary>
    /// ステージ番号 0-5 をセット
    /// Stage 0,1=Easy / 2,3=Normal / 4,5=Hard
    /// </summary>
    public void SetStage(int stage)
    {
        currentStage = Mathf.Clamp(stage, 0, MAX_STAGES - 1);
        PlayerPrefs.SetInt(STAGE_PREF_KEY, currentStage);
        PlayerPrefs.Save();
        
        Difficulty newDifficulty = GetDifficultyForStage(currentStage);
        Debug.Log($"[DifficultyManager] Stage {currentStage}/5 -> Difficulty: {newDifficulty}, SongSlot: {GetSongIndexForStage(currentStage)}");
        SetDifficulty(newDifficulty);
    }
    
    /// <summary>ステージ番号から難易度を返す</summary>
    public Difficulty GetDifficultyForStage(int stage)
    {
        if (stage <= 1) return Difficulty.Easy;
        if (stage <= 3) return Difficulty.Normal;
        return Difficulty.Hard;
    }
    
    /// <summary>ステージ番号からソングスロットを返す (0=SongA, 1=SongB)</summary>
    public int GetSongIndexForStage(int stage)
    {
        return stage % 2;
    }
    
    /// <summary>現在のステージ番号 (0-5)</summary>
    public int GetCurrentStage()
    {
        return currentStage;
    }
    
    /// <summary>後方互換: ラウンド番号 (1=Easy, 2=Normal, 3=Hard)</summary>
    public int GetCurrentRound()
    {
        return (currentStage / 2) + 1;
    }
    
    /// <summary>後方互換: SetRound(1-3) -> SetStage に変換</summary>
    public void SetRound(int round)
    {
        SetStage((Mathf.Clamp(round, 1, 3) - 1) * 2);
    }
    
    /// <summary>次のステージへ (Stage 5 後は Stage 0、広告は呼び出し元で処理)</summary>
    public void NextStage()
    {
        if (currentStage >= MAX_STAGES - 1)
        {
            Debug.Log($"[DifficultyManager] Stage {currentStage} -> Stage 0 (cycle reset)");
            SetStage(0);
        }
        else
        {
            SetStage(currentStage + 1);
        }
    }
    
    /// <summary>後方互換: NextRound</summary>
    public void NextRound() => NextStage();
    
    /// <summary>最終ステージ (Stage 5) かチェック</summary>
    public bool IsLastStage()
    {
        return currentStage >= MAX_STAGES - 1;
    }
    
    /// <summary>後方互換: Round3完了チェック</summary>
    public bool IsRound3Complete() => IsLastStage();
    
    private void ApplyDifficultyToAll()
    {
        var chartSpawner = FindObjectOfType<ChartSpawner>();
        if (chartSpawner != null)
            Debug.Log("[DifficultyManager] Notified ChartSpawner");
        Debug.Log($"[DifficultyManager] Applied settings - Speed: {GetCurrentSettings().speedMultiplier}x");
    }
    
    [ContextMenu("Fix Easy Speed 2.0")]
    private void FixEasySpeed() { easySettings.speedMultiplier = 2.0f; }
    
    [ContextMenu("Set Stage 0 (EasyA)")]   private void SetS0() => SetStage(0);
    [ContextMenu("Set Stage 1 (EasyB)")]   private void SetS1() => SetStage(1);
    [ContextMenu("Set Stage 2 (NormalA)")] private void SetS2() => SetStage(2);
    [ContextMenu("Set Stage 3 (NormalB)")] private void SetS3() => SetStage(3);
    [ContextMenu("Set Stage 4 (HardA)")]   private void SetS4() => SetStage(4);
    [ContextMenu("Set Stage 5 (HardB)")]   private void SetS5() => SetStage(5);
}
