using UnityEngine;
using UnityEngine.UI;

public class DualSideRailUI : MonoBehaviour
{
    [Header("Rail Roots")]
    public GameObject leftRailRoot;
    public GameObject rightRailRoot;

    [Header("9 Buttons Each (3x3 Grid)")]
    public Button[] leftButtons = new Button[9];
    public Button[] rightButtons = new Button[9];

    public GameLoopManager loopManager;

    private void Awake()
    {
        if (loopManager == null)
            loopManager = FindFirstObjectByType<GameLoopManager>();

        HideRails();
    }

    public void ShowRoom(string roomName, RoomItemData[] leftItems, RoomItemData[] rightItems)
    {
        leftRailRoot.SetActive(true);
        rightRailRoot.SetActive(true);

        BindSide(leftButtons, leftItems);
        BindSide(rightButtons, rightItems);

        if (loopManager != null)
            loopManager.OnEnteredRoom(roomName);
    }

    public void HideRails()
    {
        if (leftRailRoot != null) leftRailRoot.SetActive(false);
        if (rightRailRoot != null) rightRailRoot.SetActive(false);
    }

    private void BindSide(Button[] buttons, RoomItemData[] items)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Button btn = buttons[i];
            if (btn == null) continue;

            bool hasItem = items != null && i < items.Length && items[i] != null && items[i].sprite != null;
            btn.gameObject.SetActive(hasItem);

            if (!hasItem) continue;
            //Debug.Log("item Found: " + items[i].itemName);
            RoomItemData data = items[i];
           Image img = btn.transform.Find("ItemImage").GetComponent<Image>();
            if (img != null)
            {
                //Debug.Log("Image is here");
                img.sprite = data.sprite;
                img.preserveAspect = true;
            }

            btn.interactable = data.canInteract;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                if (loopManager != null)
                    loopManager.OnItemClicked(data);
            });
        }
    }
}
