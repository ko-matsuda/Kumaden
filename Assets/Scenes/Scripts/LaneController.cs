using System.Collections;
using UnityEngine;

public class LaneController : MonoBehaviour
{
    public static LaneController Instance;

    [Header("LaneL, LaneM, LaneR の MeshRenderer を登録（配列サイズ3）")]
    public MeshRenderer[] laneRenderers;

    void Awake()
    {
        Instance = this;
        foreach (var r in laneRenderers)
        {
            if (r == null) continue;
            r.enabled = false;
        }
    }

    // Pickup から呼ばれる
    public void HighlightLane(int laneIndex, float sec)
    {
        if (laneRenderers == null || laneIndex < 0 || laneIndex >= laneRenderers.Length) return;
        var r = laneRenderers[laneIndex];
        if (r == null) return;
        StartCoroutine(CoShow(r, sec));
    }

    private System.Collections.IEnumerator CoShow(MeshRenderer r, float sec)
    {
        r.enabled = true;
        yield return new WaitForSeconds(sec);
        r.enabled = false;
    }
}
