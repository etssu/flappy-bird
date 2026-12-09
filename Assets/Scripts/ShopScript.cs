using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BirdSkin
{
    public string skinName;
    public GameObject birdPrefab;
    public int price;
}
public class ShopScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public LogicScript logic;
    public GameObject mainMenuPanel;
    public GameObject shopPanel;

    public Text totalScoreText;

    public BirdSkin[] birdSkins;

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


