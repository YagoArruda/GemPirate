using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Controller : MonoBehaviour
{
    public int currentHealth = 1;
    public int maxHealth = 1;

    public float moveDelay = 0.2f;
    private float lastMoveTime;

    public int Y_upper_limit = 0;
    public int Y_lower_limit = -2;
    public int X_upper_limit = 2;
    public int X_lower_limit = -2;

    public Vector3 logicPos = new Vector3(0, -1, 0);

    private bool inputLocked = false;

    public Item_Controller item_Controller;

    public TextMeshProUGUI healthText;

    void Start()
    {
        
    }

    void Update()
    {
        int x = (int)Input.GetAxisRaw("Horizontal");
        int y = (int)Input.GetAxisRaw("Vertical");

        if (x == 0 && y == 0)
        {
            inputLocked = false;
            return;
        }

        if (!inputLocked)
        {
            movement(x, y);
        }
    }

    public void receiveDamage(int receivedDamaged)
    {
        if(this.currentHealth - receivedDamaged <= 0)
        {
            SceneManager.LoadScene("v3");
        }
        else
        {
            this.currentHealth = this.currentHealth - receivedDamaged;
            healthText.text = currentHealth.ToString();
        }

    }

    private void movement(int x, int y)
    {
        if (Time.time < lastMoveTime + moveDelay)
        {
            return;
        }

        Vector3 move = Vector3.zero;

        if (x != 0)
        {
            move = new Vector3(x, 0, 0);
        }
        else if (y != 0)
        {
            move = new Vector3(0, y, 0);
        }

        Vector3 nextPos = logicPos + move;

        if (nextPos.x >= X_lower_limit && nextPos.x <= X_upper_limit &&
            nextPos.y >= Y_lower_limit && nextPos.y <= Y_upper_limit)
        {
            logicPos = nextPos;
            Vector3 realPos = nextPos;
            if (realPos.y == 0)
            {
                realPos = new Vector3(realPos.x, -0.2f, realPos.z);
            }
            if (realPos.y == -2)
            {
                realPos = new Vector3(realPos.x, -1.8f, realPos.z);
            }

            transform.position = realPos;
            lastMoveTime = Time.time;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Tile")
        {
            collision.transform.GetComponent<SpriteRenderer>().color = Color.gray;
            collision.transform.GetComponent<BoxCollider2D>().enabled = false;
            Debug.Log("tomou dano");
            receiveDamage(1);
        }
        else if(collision.transform.tag == "Item")
        {
            int item = collision.transform.GetComponent<Tile_Controller>().getCurrentItem();

            item_Controller.useItem(item);

            if (item == 1)
            {
                currentHealth += 1;
                healthText.text = currentHealth.ToString();
            }
            else if(item == 2)
            {
                Color novaCor = Color.HSVToRGB(Random.Range(0f, 1f), 0.8f, 1f);
                this.transform.GetChild(0).transform.GetComponent<SpriteRenderer>().color = novaCor;
            }

            collision.transform.gameObject.SetActive(false);
        }
    }
}
