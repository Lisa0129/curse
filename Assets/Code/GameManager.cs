using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public int steps; //剩餘使用步數
    public TextMeshProUGUI stepsText; //顯示剩餘步數的文字
    public bool Win = false; //是否勝利
    //public int ThisPoint; //本局分數
    public TextMeshProUGUI ThisPointText; //顯示本局分數的文字
    public TextMeshProUGUI GetFishText; //顯示獲得魚的文字
    public int GetFishCount; //獲得魚的數量
    public int point; //分數
    public TextMeshProUGUI pointText; //顯示分數的文字
    public FlipSquare flipSquare;
    public DataManager dataManager;
    public bool TimeStop; //是否暫停時間
    public int TimeLevel = 1; //時間等級
    public float ghostTime = 10f;
    public TextMeshProUGUI TimeText; //顯示剩餘時間的文字
    public bool isGhostTime = false; //是否進入怨靈時間
    public GameObject LosePanel; //遊戲失敗面板
    public GameObject endGamePanel; //遊戲結束面板
    public GameObject SeparationWall; //分隔牆
    public GameObject ToolChoosePanel; //選擇道具面板
    public int Tool1Count; //道具1數量
    public int Tool2Count; //道具2數量
    public int Tool3Count; //道具3數量
    public TextMeshProUGUI Tool1CountText; //顯示道具1數量的文字
    public TextMeshProUGUI Tool2CountText; //顯示道具2數量的文字
    public TextMeshProUGUI Tool3CountText; //顯示道具3數量的文字
    public TextMeshProUGUI Tool1Text; //顯示道具1的文字
    public TextMeshProUGUI Tool2Text; //顯示道具2的文字
    public TextMeshProUGUI Tool3Text; //顯示道具3的文字
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dataManager = FindFirstObjectByType<DataManager>();
        dataManager.LoadData();
        ToolChoosePanel.SetActive(true);
        //NewRound();
    }

    // Update is called once per frame
    void Update()
    {
        if (ghostTime > 0 && !TimeStop)
        {
            ghostTime -= Time.deltaTime;
            TimeText.text = Mathf.CeilToInt(ghostTime).ToString();
        }
        else
        {
            if (!isGhostTime && !TimeStop)
            {
                TimeText.text = "0";
                isGhostTime = true;
                flipSquare = FindFirstObjectByType<FlipSquare>();
                flipSquare.GhostTime();
            }
        }
    }

    public void ToolChooseEnd()
    {
        ToolChoosePanel.SetActive(false);
        Tool1Text.text = Tool1Count.ToString();
        Tool2Text.text = Tool2Count.ToString();
        Tool3Text.text = Tool3Count.ToString();
        NewRound();
    }

    public void Tool1Choose()
    {
        Tool1Count++;
        Tool1CountText.text = Tool1Count.ToString();
    }

    public void Tool2Choose()
    {
        Tool2Count++;
        Tool2CountText.text = Tool2Count.ToString();
    }

    public void Tool3Choose()
    {
        Tool3Count++;
        Tool3CountText.text = Tool3Count.ToString();
    }

    IEnumerator BeforeNew()
    {
        yield return new WaitForSeconds(2f);
        flipSquare = FindFirstObjectByType<FlipSquare>();
        flipSquare.ReClean();
        TimeStop = false;
        SeparationWall.SetActive(false);

    }

    public void NewRound() //刷新
    {
        SeparationWall.SetActive(true);
        Time.timeScale = 1f; //恢復遊戲
        TimeStop = true;
        endGamePanel.SetActive(false);
        flipSquare = FindFirstObjectByType<FlipSquare>();
        flipSquare.BeforeClean();
        StartCoroutine(BeforeNew());
        AddPoint();
        steps = 20;
        stepsText.text = steps.ToString();
        if (TimeLevel == 1)
        {
            ghostTime = 10f;
        }
        else if (TimeLevel == 2)
        {
            ghostTime = 9f;
        }
        else if (TimeLevel == 3)
        {
            ghostTime = 8f;
        }
        else if (TimeLevel == 4)
        {
            ghostTime = 7f;
        }
        else if (TimeLevel == 5)
        {
            ghostTime = 6f;
        }
        else if (TimeLevel == 6)
        {
            ghostTime = 5f;
        }
        isGhostTime = false;
        if (TimeLevel < 6)
        {
            TimeLevel++;
        }

    }


    public void AddPoint()
    {
        if (Win)
        {
            point = point + 25 + (steps * 1);
        }
        else
        {
            point = 0;
        }
        pointText.text = point.ToString();
    }

    public void endGame()
    {
        LosePanel.SetActive(false);
        Win = false;
        Debug.Log("Game Over");
        ThisPointText.text = point.ToString();
        GetFishCount = point / 100;
        GetFishText.text = GetFishCount.ToString();
        endGamePanel.SetActive(true);
        dataManager = FindFirstObjectByType<DataManager>();
        dataManager.driedFish += GetFishCount;
        dataManager.SaveData();
        Time.timeScale = 0f; //暫停遊戲
    }

    public void LoseGame()
    {
        LosePanel.SetActive(true);
        Time.timeScale = 0f; //暫停遊戲
    }

    public void GiveUp()//放棄
    {
        endGame();
    }

    public void NextRound()//下一局
    {
        TimeLevel = 1; // 重置時間等級
        AddPoint();
        Tool1Count = 0;
        Tool2Count = 0;
        Tool3Count = 0;
        Tool1CountText.text = Tool1Count.ToString();
        Tool2CountText.text = Tool2Count.ToString();
        Tool3CountText.text = Tool3Count.ToString();
        ToolChoosePanel.SetActive(true);
        endGamePanel.SetActive(false);
        //NewRound();
    }



    public void move()
    {
        if (steps > 0)
        {
            steps--;
            stepsText.text = steps.ToString();
            if (steps <= 0)
            {
                LoseGame();
            }
        }
    }

    public void Tool3()
    {
        if (Tool3Count > 0)
        {
            if (ghostTime > 0)
            {
                ghostTime = ghostTime + 5f;
                Tool3Count--;
                Tool3Text.text = Tool3Count.ToString();
            }
        }
    }
}
