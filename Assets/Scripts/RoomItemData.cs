using UnityEngine;

[System.Serializable]
public class RoomItemData : MonoBehaviour
{
    public string itemName;
    public Sprite sprite;
    public string actionKey;
    public bool canInteract = true;
}
