using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlitchNPCScript : MonoBehaviour
{
    public GameObject[] targetPositions;
    public float moveSpeed = 5f;

    void Start()
    {
        if (targetPositions.Length > 0)
        {
            StartCoroutine(MoveToRandomPosition());
        }
    }

    IEnumerator MoveToRandomPosition()
    {
        while (true)
        {
            Vector3 targetPosition = targetPositions[Random.Range(0, targetPositions.Length)].transform.position;
            while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }
        }
    }
}
