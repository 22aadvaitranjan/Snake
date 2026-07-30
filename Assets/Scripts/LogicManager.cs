using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class SnakeScript : MonoBehaviour
{
    private Vector3Int input;
    public GameObject segment;
    public float gridSize = 1f;
    public List<Transform> segmentList = new List<Transform>();
    private Vector3 direction;
    private float timer = 0;
    void Start()
    {
        segmentList.Add(this.transform);
        Grow();
        Grow();
    }

    // Update is called once per frame
    void Update()
    {      
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) {
            if (direction.y == 0) input = Vector3Int.up;
        } else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) {
            if (direction.y == 0) input = Vector3Int.down;
        } else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) {
            if (direction.x == 0) input = Vector3Int.left;
        } else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) {
            if (direction.x == 0) input = Vector3Int.right;
        }
        

        timer += Time.deltaTime;
        if (timer >= 0.5f)
        {
            Move();
            timer = 0;
            
        }
    }
    [ContextMenu("Testing Growth")]
    void Grow()
    {
        GameObject currentSegment = Instantiate(segment);
        currentSegment.transform.position = segmentList[segmentList.Count-1].position;
        segmentList.Add(currentSegment.transform);
    }

    void Move()
    {
        if (input != Vector3Int.zero) {
            direction = input;
        }
        Vector3 newPos = transform.position + direction;
        transform.position = newPos;
        int i = segmentList.Count-1;
        while (i!= 0)
        {
            segmentList[i].position = segmentList[i-1].position;
            i--;
        }    
    }
}
