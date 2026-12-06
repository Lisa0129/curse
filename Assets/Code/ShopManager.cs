using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject lotteryPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
