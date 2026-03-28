using UnityEngine;

[System.Serializable]
public class SongData
{
    public AudioClip audioClip;
    public TextAsset chartJson;
}

public class SongLoopController : MonoBehaviour
{
    [Header("Songs Day (Easy)")]
    [SerializeField] private SongData[] songs = new SongData[2];

    [Header("Songs Dusk/Evening (Normal)")]
    [SerializeField] private SongData[] songsDusk = new SongData[2];

    [Header("Songs Night (Hard)")]
    [SerializeField] private SongData[] songsNight = new SongData[2];

    [Header("References")]
    [SerializeField] private ChartSpawner chartSpawner;
    [SerializeField] private Conductor conductor;

    [Header("Result UI")]
    [SerializeField] private GameObject resultCanvas;
    [SerializeField] private ResultCaller resultCaller;

    private bool isTransitioning = false;
    private AudioSource musicSource;
    private SongData currentSong;

    void Awake()
    {
        Debug.Log("[SongLoopController] Awake called");

        if (conductor == null)
            conductor = FindObjectOfType<Conductor>();

        if (conductor != null)
            musicSource = conductor.GetComponent<AudioSource>();

        // ステージ番号から曲配列とインデックスを決定
        if (DifficultyManager.Instance != null)
        {
            int stage = DifficultyManager.Instance.GetCurrentStage();
            int songIndex = DifficultyManager.Instance.GetSongIndexForStage(stage);
            Difficulty diff = DifficultyManager.Instance.GetCurrentDifficulty();

            SongData[] pool;
            if (diff == Difficulty.Hard && songsNight.Length > 0 && songsNight[0].audioClip != null)
                pool = songsNight;
            else if (diff == Difficulty.Normal && songsDusk.Length > 0 && songsDusk[0].audioClip != null)
                pool = songsDusk;
            else
                pool = songs;

            currentSong = pool[Mathf.Clamp(songIndex, 0, pool.Length - 1)];
            Debug.Log($"[SongLoopController] Stage={stage}, Difficulty={diff}, SongIndex={songIndex}, Clip={currentSong?.audioClip?.name}");
        }
        else
        {
            currentSong = songs.Length > 0 ? songs[0] : null;
            Debug.LogWarning("[SongLoopController] DifficultyManager not found, using songs[0]");
        }

        // ResultCanvas キャッシュ
        if (resultCanvas == null)
        {
            var canvases = FindObjectsOfType<Canvas>(true);
            foreach (var c in canvases)
            {
                if (c.name == "ResultCanvas")
                {
                    resultCanvas = c.gameObject;
                    break;
                }
            }
        }

        if (resultCanvas != null)
        {
            resultCanvas.SetActive(false);
            Debug.Log("[SongLoopController] ResultCanvas hidden in Awake");
        }
        else
        {
            Debug.LogError("[SongLoopController] ResultCanvas NOT FOUND in Awake");
        }

        // SafeArea 表示
        var safeArea = GameObject.Find("SafeArea");
        if (safeArea != null)
        {
            var cg = safeArea.GetComponent<CanvasGroup>();
            if (cg != null) { cg.alpha = 1f; cg.interactable = true; cg.blocksRaycasts = true; }
        }

        // MusicEndWatcher / CookingResultSequence を最初から有効化（1曲構成）
        var mew = FindObjectOfType<MusicEndWatcher>();
        var crs = FindObjectOfType<CookingResultSequence>();

        if (mew != null)
        {
            mew.ResetForNewSong();
            if (currentSong?.audioClip != null)
                mew.verse1EndSec = currentSong.audioClip.length - 0.3f;
            mew.enabled = true;
            Debug.Log($"[SongLoopController] MusicEndWatcher enabled, verse1EndSec={mew.verse1EndSec}");
        }
        if (crs != null)
        {
            crs.ResetForNewSong();
            crs.enabled = true;
            Debug.Log("[SongLoopController] CookingResultSequence enabled");
        }

        // 曲セット
        if (musicSource != null && currentSong?.audioClip != null)
            musicSource.clip = currentSong.audioClip;

        LoadChart();
        Debug.Log($"[SongLoopController] Setup complete - clip={currentSong?.audioClip?.name}");
    }

    void Update()
    {
        if (musicSource == null || conductor == null)
            return;

        if (!isTransitioning && musicSource.isPlaying &&
            musicSource.time >= musicSource.clip.length - 0.5f)
        {
            Debug.Log("[SongLoopController] Song finished -> Result");
            isTransitioning = true;
            ShowResult();
        }
    }

    void ShowResult()
    {
        Debug.Log("[SongLoopController] ShowResult called");

        if (resultCaller != null)
        {
            Debug.Log("[SongLoopController] Calling ResultCaller.TriggerResult()");
            resultCaller.TriggerResult();
        }
        else
        {
            Debug.LogError("[SongLoopController] ResultCaller reference is NULL!");
            if (resultCanvas != null)
            {
                resultCanvas.SetActive(true);
                var cg = resultCanvas.GetComponent<CanvasGroup>();
                if (cg != null) { cg.alpha = 1f; cg.interactable = true; cg.blocksRaycasts = true; }
            }
        }
    }

    void LoadChart()
    {
        if (chartSpawner == null)
            chartSpawner = FindObjectOfType<ChartSpawner>();

        if (chartSpawner == null)
        {
            Debug.LogError("[SongLoopController] ChartSpawner not found");
            return;
        }

        chartSpawner.ResetForNewSong();

        if (currentSong?.chartJson != null)
            chartSpawner.LoadChartFromJson(currentSong.chartJson.text);
    }
}