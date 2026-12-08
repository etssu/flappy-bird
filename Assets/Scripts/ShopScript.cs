using UnityEngine;
using UnityEngine.UI;

public class ShopScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public LogicScript logic;
    public GameObject mainMenuPanel;
    public GameObject shopPanel;

    public Text totalScoreText;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    public void OpenShop()
    {
        mainMenuPanel.SetActive(false);
        shopPanel.SetActive(true);

        totalScoreText.text = logic.totalScore.ToString();
    }

    public void CloseShop()
    {
        mainMenuPanel.SetActive(true);
        shopPanel.SetActive(false);
    }
    

    
}
