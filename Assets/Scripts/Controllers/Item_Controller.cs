using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Item_Controller : MonoBehaviour
{
    public int atackCount = 0;

    public List<GameObject> tiles = new List<GameObject>();

    public List<Sprite> itemsSprites = new List<Sprite>();

    public int gems = 0;

    public TextMeshProUGUI gemText;

    void Start()
    {
        
    }

    void Update()
    {
        alterItem();
    }

    public void addAtackCount(int addCount)
    {
        this.atackCount += addCount;
    }

    public void alterItem()
    {
        if (atackCount >= 2)
        {
            atackCount = 0;

            GameObject selectedTile = tiles[Random.Range(0, tiles.Count)].transform.GetChild(0).gameObject;
            selectedTile.SetActive(true);
            //int item = Random.Range(0, itemsSprites.Count-1);
            int item = GetRandomItemIndex();
            selectedTile.GetComponent<Tile_Controller>().setItem(item, itemsSprites[item]);

        }
    }

    int GetRandomItemIndex()
    {
        float roll = Random.value; // 0.0 a 1.0

        if (roll < 0.9f)
            return 0;
        else if (roll < 0.95f)
            return 1;
        else
            return 2;
    }

    public void addGem(int addGems)
    {
        this.gems += addGems;
    }

    public void useItem(int itemId)
    {
        switch (itemId)
        {
            case 0:
                gems++;
                gemText.text = gems.ToString();
                break;
            case 1:
                break;
            case 2:
                gems+= Random.Range(1,3);
                gemText.text = gems.ToString();
                break;
            default:
                break;
        }
    }
}
