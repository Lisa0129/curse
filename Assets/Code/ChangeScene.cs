using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ChangeToPlayScene()
    {
        SceneManager.LoadScene(1);
    }

    public void ChangeToMenuScene()
    {
        SceneManager.LoadScene(0);
    }

    public void ChangeToShopScene()
    {
        SceneManager.LoadScene(2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
