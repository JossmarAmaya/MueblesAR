using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemButtonManager : MonoBehaviour
{
    private string itemName;
    private string itemDescription;
    private Sprite itemImage;
    private GameObject item3DModel;
    private ARInteractionsManager interactionsManager;

    public string ItemName
    {
        set { itemName = value; }
    }

    public string ItemDescription
    {
        set { itemDescription = value; }
    }

    public Sprite ItemImage
    {
        set { itemImage = value; }
    }

    public GameObject Item3DModel
    {
        set { item3DModel = value; }
    }

    void Start()
    {
        TextMeshProUGUI nameText = transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
        if (nameText != null)
            nameText.text = itemName;

        TextMeshProUGUI descriptionText = transform.Find("ItemDescription")?.GetComponent<TextMeshProUGUI>();
        if (descriptionText != null)
            descriptionText.text = itemDescription;

        RawImage rawImage = transform.Find("ItemImage")?.GetComponent<RawImage>();
        if (rawImage != null && itemImage != null)
        {
            rawImage.texture = itemImage.texture;
        }
        else
        {
            Debug.LogError("No se encontró RawImage o itemImage está vacío");
        }

        Button button = GetComponent<Button>();
        if (button != null && GameManager.instance != null)
        {
            button.onClick.AddListener(GameManager.instance.ARPosition);
            button.onClick.AddListener(Create3DModel);

            interactionsManager = FindObjectOfType<ARInteractionsManager>();
        }
        else
        {
            Debug.LogError("Falta el Button o GameManager.instance es null");
        }
    }

    private void Create3DModel()
    {
        if (item3DModel != null)
        {
           interactionsManager.Item3DModel = Instantiate(item3DModel);
        }
        else
        {
            Debug.LogError("item3DModel está vacío");
        }
    }
}