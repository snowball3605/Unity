using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Note : MonoBehaviour
{
    public int column;
    public float hitTime;    // 開始時間
    public float endTime;    // 結束時間
    public bool isLongNote => endTime > hitTime + 0.01f; // 增加微小誤差判斷

    public bool isHit = false;
    public bool isMissed = false;
    public bool isHolding = false;
    
    private float fallSpeed;

    public RectTransform rt;
    
    // 如果你有單獨的圖片組件，可以在這裡賦值
    public Image noteImage; 

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        if (noteImage == null) noteImage = GetComponent<Image>();
    
        // 加這一行
        fallSpeed = NoteSpeedManager.GetNoteSpeed();
    }
    
    void Update()
    {
        if (isHit || isMissed) return;
        rt.anchoredPosition += Vector2.down * fallSpeed * Time.deltaTime;
    }

    // 更新音符的視覺外觀
    public void SetupVisual(float fallSpeed)
    {
        if (rt == null) rt = GetComponent<RectTransform>();

        if (isLongNote)
        {
            float duration = endTime - hitTime;
            // 根據時間長度計算像素高度
            float height = duration * fallSpeed;
            
            // 1. 設定 Pivot 到底部中心 (0.5, 0)
            // 這樣音符的「座標」就會代表它的「開頭（底部）」，往上延伸
            rt.pivot = new Vector2(0.5f, 0f);
            
            // 2. 設定高度 (寬度保持跟你的 Prefab 一樣，假設是 100)
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, height);
            
            // 3. 顏色區分（方便除錯，長按變黃色）
            if (noteImage != null) noteImage.color = Color.yellow;
        }
        else
        {
            // 1. 普通音符中心點設為 (0.5, 0.5)
            rt.pivot = new Vector2(0.5f, 0.5f);
            
            // 2. 確保普通音符有固定的高度 (例如 50)
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 50f);
            
            // 3. 普通音符顏色（白色）
            if (noteImage != null) noteImage.color = Color.white;
        }

        // 重置縮放，防止物件池回收時縮放亂掉
        rt.localScale = Vector3.one;
    }
}
