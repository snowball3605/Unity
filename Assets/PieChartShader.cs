using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PieChartShader : MonoBehaviour
{
    [System.Serializable]
    public class PieSlice
    {
        public string label;
        public float value;
        public Color color;
    }

    public PieSlice[] slices = new PieSlice[4];
    public Image targetImage; // 套用 PieChart Material 的 Image

    void Start()
    {
        UpdateChart();
    }

    // Inspector 調整時即時更新
    void OnValidate()
    {
        if (targetImage != null) UpdateChart();
    }

    public void UpdateChart()
    {
        float total = 0f;
        foreach (var s in slices) total += s.value;

        Material mat = targetImage.material;
        float accum = 0f;

        for (int i = 0; i < slices.Length; i++)
        {
            accum += slices[i].value / total;
            mat.SetColor("_Color" + i, slices[i].color);
            mat.SetFloat("_End" + i, accum);
        }
    }
}
