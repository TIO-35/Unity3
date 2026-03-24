using UnityEngine;
//using UnityEngine.UI;
using System.Collections.Generic;

public class HealthUI1 : MonoBehaviour
{
    public GameObject heartPrefab; // ハートのプレハブ
 
    private List<GameObject> hearts = new List<GameObject>();

    void Start()
    {
   
    }

    public void UpdateHealth(int currentHealth)
    {
        // 既存のハートを削除
        foreach (GameObject h in hearts) Destroy(h);
        hearts.Clear();

        // 新しい体力分だけ生成
        for (int i = 0; i < currentHealth; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, transform);
            hearts.Add(newHeart);
        }
    }
}
