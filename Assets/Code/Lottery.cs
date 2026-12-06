using UnityEngine;

public class Lottery : MonoBehaviour
{
    public GameObject lotteryPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Back()
    {
       lotteryPanel.SetActive(false);
    }

    public void PlayLottery()
    {
        int randomNumber = Random.Range(1, 101);
        if (randomNumber <= 10)
        {
            Debug.Log("得到新衣服");
        }
        else if (randomNumber <= 40)
        {
            Debug.Log("得到新家具");
        }
        else
        {
            Debug.Log("得到抽獎券");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
