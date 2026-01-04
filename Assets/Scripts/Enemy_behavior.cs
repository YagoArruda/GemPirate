using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_behavior : MonoBehaviour
{
    public List<GameObject> tiles = new List<GameObject>();

    public List<AttackPattern> attacks = new List<AttackPattern>();

    public float attackInterval = 2f;

    public float telegraphTime = 0.8f;
    public Player_Movement player;

    private bool attacking;

    void Start()
    {
        attacks.Add(new AttackPattern
        {
            attackName = "Diagonal",
            affectedGrids = new List<int> { 1, 5, 9 }
        });

        attacks.Add(new AttackPattern
        {
            attackName = "Diagonal",
            affectedGrids = new List<int> { 3, 5, 7 }
        });

        attacks.Add(new AttackPattern
        {
            attackName = "Cruz",
            affectedGrids = new List<int> { 2, 4, 5, 6, 8 }
        });

        attacks.Add(new AttackPattern
        {
            attackName = "2",
            affectedGrids = new List<int> { 2, 5, 8 }
        });

        attacks.Add(new AttackPattern
        {
            attackName = "3",
            affectedGrids = new List<int> { 1, 2, 3 }
        });

        attacks.Add(new AttackPattern
        {
            attackName = "Cruz",
            affectedGrids = new List<int> { 7, 8, 9 }
        });

        attacks.Add(new AttackPattern
        {
            attackName = "Cruz",
            affectedGrids = new List<int> { 1, 2, 3, 4, 6, 7 ,8 ,9 }
        });
        //affectedGrids = new List<int> { 1, 2, 3, 4, 5, 6, 7 ,8 ,9 }
        StartCoroutine(AttackLoop());
    }

    void Update()
    {

    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            if (!attacking)
            {
                AttackPattern attack = GetRandomAttack();
                yield return StartCoroutine(ExecuteAttack(attack));
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

    IEnumerator ExecuteAttack(AttackPattern attack)
    {
        attacking = true;

        foreach (int grid in attack.affectedGrids)
        {
            tiles[grid - 1].GetComponent<SpriteRenderer>().color = Color.red;
        }

        yield return new WaitForSeconds(telegraphTime);

        DealDamageIfPlayerInAttack(attack);

        cleanTiles();

        attacking = false;
    }

    void DealDamageIfPlayerInAttack(AttackPattern attack)
    {
        Player_Movement playerMovement = player.GetComponent<Player_Movement>();

        int playerGrid = LogicPosToGridNumber(playerMovement.logicPos);

        if (attack.affectedGrids.Contains(playerGrid))
        {
            Debug.Log($"Jogador tomou dano! {playerGrid}");
            // player.TakeDamage(1);
        }
    }

    int LogicPosToGridNumber(Vector3 logicPos)
    {
        int x = (int)logicPos.x; // -1, 0, 1
        int y = (int)logicPos.y; // 0, -1, -2

        // Normaliza para 0..2
        int col = x + 1;
        int row = Mathf.Abs(y);

        return row * 3 + col + 1;
    }

    void cleanTiles()
    {
        foreach (GameObject grid in tiles)
        {

            grid.transform.GetComponent<SpriteRenderer>().color = Color.white;
        }
    }

    AttackPattern GetRandomAttack()
    {
        return attacks[Random.Range(0, attacks.Count)];
    }

}

/*[System.Serializable]
public class AttackPattern
{
    public string attackName;
    public List<int> affectedGrids;
}*/
