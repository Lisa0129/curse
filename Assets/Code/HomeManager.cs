using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class HomeManager : MonoBehaviour
{
    public DataManager dataManager;
    public TextMeshProUGUI DriedFishText; // 顯示小魚乾數量的文字
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dataManager = FindFirstObjectByType<DataManager>();
        dataManager.LoadData();
        DriedFishText.text = dataManager.driedFish.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
