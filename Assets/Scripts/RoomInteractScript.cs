using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RoomInteractScript : MonoBehaviour
{
    public string roomName;
    
     [Header("Max 9 items each (3x3 grid of 100x100 buttons)")]
    public RoomItemData[] leftItems = new RoomItemData[9];
    public RoomItemData[] rightItems = new RoomItemData[9]; 

    private DualSideRailUI railUI;

    private void Reset() {
        GetComponent<Collider2D>().isTrigger = true;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Awake()
    {
        if(railUI == null)
            railUI = FindFirstObjectByType<DualSideRailUI>();
    }
   private void OnTriggerEnter2D(Collider2D other) {
        if(other.CompareTag("Player") && railUI != null)
        {
            railUI.ShowRoom(roomName, leftItems, rightItems);
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        Debug.Log("Someone Left");
        if(other.CompareTag("Player") && railUI != null)
        {
            railUI.HideRails();
        }
    }
}
