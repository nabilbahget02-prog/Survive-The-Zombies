using UnityEngine;

public class MoveBackGround : MonoBehaviour
{
    private MoveSoldier movethegame;
    private int speed = 10;
    private Vector3 StartPos;
    private BoxCollider BackGround_BC;
    private float repeatBackGround;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartPos = transform.position;
        BackGround_BC = GetComponent<BoxCollider>();
        repeatBackGround = BackGround_BC.size.z / 2;
        movethegame = FindFirstObjectByType<MoveSoldier>();
    }

    // Update is called once per frame
    void Update()
    {
        //  -24.5
        if (movethegame.isGamestart)
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime);
            if (transform.position.z < StartPos.z - repeatBackGround)
            {
                transform.position = StartPos;
            }
        }
    }
}
