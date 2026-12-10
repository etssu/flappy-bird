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
    public Transform birdGrid;

    void Start()
    {
        Debug.Log("Shop Start работает");
        Debug.Log("BirdGrid children: " + birdGrid.childCount);
        Debug.Log("BirdSkins: " + birdSkins.Length);
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        CreateBirdSlots();
        FillBirdSlots();
    }
    void CreateBirdSlots()
    {
        Transform template = birdGrid.GetChild(0);

        for (int i = 1; i < birdSkins.Length; i++)
        {
            Transform slot = birdGrid.GetChild(i);

            for (int j = 0; j < template.childCount; j++)
            {
                Instantiate(template.GetChild(j).gameObject, slot, false);
            }
        }
    }

    void FillBirdSlots()
    {
        for (int i = 0; i < birdSkins.Length; i++)
        {
            Transform slot = birdGrid.GetChild(i);

            Text nameText = slot.Find("BirdName").GetComponent<Text>();
            Text priceText = slot.Find("BirdPrice").GetComponent<Text>();

            nameText.text = birdSkins[i].skinName;
            priceText.text = birdSkins[i].price.ToString();
        }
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


