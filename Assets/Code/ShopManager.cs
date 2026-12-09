using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShopManager : MonoBehaviour
{
    public DataManager dataManager;
    public GameObject lotteryPanel;
    public TextMeshProUGUI DriedFishText; // 顯示小魚乾數量的文字
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dataManager = FindFirstObjectByType<DataManager>();
        dataManager.LoadData();
        DriedFishText.text = dataManager.driedFish.ToString();
    }

    public void OpenLottery()
    {
        lotteryPanel.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
