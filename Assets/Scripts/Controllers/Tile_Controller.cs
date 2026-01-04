using UnityEngine;

public class Tile_Controller : MonoBehaviour
{
    public int currentItem = -1;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public int getCurrentItem()
    {
        return currentItem;
    }

    public void setItem(int itemId, Sprite itemSprite)
    {
        currentItem = itemId;
        //.GetChild(0).transform.
        this.transform.GetComponent<SpriteRenderer>().sprite = itemSprite;
        //this.transform.GetChild(0).gameObject.SetActive(true);

    }

    public void cleanItem()
    {
        currentItem = -1;
        this.transform.gameObject.SetActive(false);
    }
}
