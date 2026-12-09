using UnityEngine;

public class DataManager : MonoBehaviour
{
    public int driedFish; //小魚乾數量
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("DriedFish", driedFish);
        PlayerPrefs.Save();
    }

    public void LoadData()
    {
        driedFish = PlayerPrefs.GetInt("DriedFish", 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
