using UnityEngine;
using UnityEngine.Rendering;

public class Player_Movement : MonoBehaviour
{
    public float moveDelay = 0.2f;
    private float lastMoveTime;

    public int Y_upper_limit = 0;
    public int Y_lower_limit = -2;
    public int X_upper_limit = 2;
    public int X_lower_limit = -2;

    public Vector3 logicPos = new Vector3(0,-1,0);

    private bool inputLocked = false;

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

    private void movement(int x, int y)
    {
        if (Time.time < lastMoveTime + moveDelay)
        {
            return;
        }

        //int x = (int)Input.GetAxisRaw("Horizontal");
        //int y = (int)Input.GetAxisRaw("Vertical");

        Vector3 move = Vector3.zero;

        if (x != 0)
        {
            move = new Vector3(x, 0, 0);
        }
        else if (y != 0)
        {
            move = new Vector3(0, y, 0);
        }

        Vector3 nextPos = logicPos + move;//transform.position + move;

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

}
