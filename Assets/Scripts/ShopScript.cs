using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BirdSkin
{
    public string skinName;
    public GameObject birdPrefab;
    public int price;
    public bool isOwned;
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
    private int selectedSkinIndex = 0;

    void Start()
    {
        Debug.Log("Shop Start работает");
        Debug.Log("BirdGrid children: " + birdGrid.childCount);
        Debug.Log("BirdSkins: " + birdSkins.Length);
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        FillBirdSlots();
    }

    void FillBirdSlots()
    {
        for (int i = 0; i < birdSkins.Length; i++)
        {
            Transform slot = birdGrid.GetChild(i);
            Transform birdImg = slot.Find("BirdImage");

            GameObject bird = Instantiate(birdSkins[i].birdPrefab, birdImg);
            bird.transform.localPosition = Vector3.zero;
            bird.transform.localRotation = Quaternion.identity;
            bird.transform.localScale = new Vector3(-1, 1, 1) * 25f;

            Rigidbody2D rb = bird.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.simulated = false;
            }

            Text nameText = slot.Find("BirdName").GetComponent<Text>();
            Button skinButton = slot.Find("SkinButton").GetComponent<Button>();
            TMP_Text buttonText = skinButton.GetComponentInChildren<TMP_Text>();

            if (!birdSkins[i].isOwned)
            {
                buttonText.text = "BUY - " + birdSkins[i].price;
            }

            int skinIndex = i;
            skinButton.onClick.AddListener(() => OnSkinButtonClick(skinIndex));

            nameText.text = birdSkins[i].skinName;

            UpdateSkinButton(i);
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

    void UpdateSkinButton(int index)
    {
        Transform slot = birdGrid.GetChild(index);

        Button skinButton = slot.Find("SkinButton").GetComponent<Button>();
        TMP_Text buttonText = skinButton.GetComponentInChildren<TMP_Text>();

        if (index == selectedSkinIndex)
        {
            buttonText.text = "SELECTED";
            skinButton.interactable = false;
        }
        else if (birdSkins[index].isOwned)
        {
            buttonText.text = "OWNED";
            skinButton.interactable = true;
        }
        else
        {
            buttonText.text = "BUY - " + birdSkins[index].price;
            skinButton.interactable = true;
        }
    }

    void OnSkinButtonClick(int index)
    {
        if (birdSkins[index].isOwned)
        {
            selectedSkinIndex = index;
            UpdateAllSkinButtons();
        }
        else
        {
            BuySkin(index);
        }
    }

    void UpdateAllSkinButtons()
    {
        for (int i = 0; i < birdSkins.Length; i++)
        {
            UpdateSkinButton(i);
        }
    }

    void BuySkin(int index)
    {
        if (logic.totalScore < birdSkins[index].price)
        {
            Debug.Log("Not enough score!");
            return;
        }

        logic.totalScore -= birdSkins[index].price;
        birdSkins[index].isOwned = true;

        totalScoreText.text = logic.totalScore.ToString();

        selectedSkinIndex = index;

        UpdateAllSkinButtons();
    }

}


