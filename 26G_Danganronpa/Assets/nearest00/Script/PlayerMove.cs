
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;

    private bool isMoving;
    private Vector3 targetPosition;

    void Start()
    {
        targetPosition = transform.position;
    }

    void Update()
    {
        if (isMoving) return;

        if (Keyboard.current == null) return;

        Vector3 direction = Vector3.zero;

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.wKey.isPressed)
        {
            direction = Vector3.up;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame ||
                 Keyboard.current.sKey.isPressed)
        {
            direction = Vector3.down;
        }
        else if (Keyboard.current.aKey.wasPressedThisFrame ||
                 Keyboard.current.aKey.isPressed)
        {
            direction = Vector3.left;
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame ||
                 Keyboard.current.dKey.isPressed)
        {
            direction = Vector3.right;
        }

        if (direction == Vector3.zero) return;

        // 현재 위치를 그리드 좌표로 보정
        Vector3 currentPos = new Vector3(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y),
            0
        );

        // 다음 이동 위치 계산
        Vector3 targetPos = currentPos + direction;

        // 벽 검사
        if (GridManager.instance.IsWall(targetPos))
            return;

        targetPosition = targetPos;

        StartCoroutine(Move());
    }

    IEnumerator Move()
    {
        isMoving = true;

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        // 최종 위치 보정
        transform.position = new Vector3(
            Mathf.Round(targetPosition.x),
            Mathf.Round(targetPosition.y),
            0
        );

        isMoving = false;
    }
}
