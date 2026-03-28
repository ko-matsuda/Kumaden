using System.Collections;
using UnityEngine;

public class LaneTapIndicator : MonoBehaviour
{
    public static LaneTapIndicator Instance { get; private set; }

    [Header("表示時間（秒）")]
    public float showDuration = 0.15f;

    [Header("プレイヤーからのZオフセット")]
    public float offsetZ = -3f;

    [Header("地面からの高さ")]
    public float groundY = 0f;

    private MeshRenderer[] _mrs  = new MeshRenderer[3];
    private bool[]         _busy = new bool[3];
    private Transform      _player;
    private float[]        _laneX = new float[] { -2.5f, 0f, 2.5f };

    void Awake()
    {
        Instance = this;

        var mover = FindObjectOfType<PlayerLaneMover>();
        if (mover != null)
        {
            _player = mover.transform;
            if (mover.laneX != null && mover.laneX.Length == 3)
                _laneX = mover.laneX;
        }

        string[] names = { "LaneTapL", "LaneTapM", "LaneTapR" };
        for (int i = 0; i < 3; i++)
        {
            var go = GameObject.Find(names[i]);
            if (go != null) _mrs[i] = go.GetComponent<MeshRenderer>();
            if (_mrs[i] != null) _mrs[i].enabled = false;
            Debug.Log($"[LaneTapIndicator] {names[i]} → {_mrs[i]}");
        }
    }

    void Update()
    {
        if (_player == null) return;
        float targetZ = _player.position.z + offsetZ;
        for (int i = 0; i < 3; i++)
        {
            if (_mrs[i] == null) continue;
            _mrs[i].transform.position = new Vector3(_laneX[i], groundY, targetZ);
        }
    }

    public void Flash(int lane)
    {
        if (lane < 0 || lane >= 3) return;
        if (_mrs[lane] == null) { Debug.LogWarning($"[LaneTapIndicator] _mrs[{lane}] null"); return; }
        if (_busy[lane]) return;
        StartCoroutine(DoShow(lane));
    }

    IEnumerator DoShow(int i)
    {
        _busy[i]        = true;
        _mrs[i].enabled = true;
        yield return new WaitForSeconds(showDuration);
        _mrs[i].enabled = false;
        _busy[i]        = false;
    }
}
