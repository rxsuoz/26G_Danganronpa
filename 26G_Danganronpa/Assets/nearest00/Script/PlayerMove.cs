
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMove : MonoBehaviour
{
    public Animator anim;

    public float moveSpeed = 5f;

    private bool isMoving;
    private Vector3 targetPosition;

    void Start()
    {
        targetPosition = transform.position;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 이동 중이 아닐 때만 다음 이동 입력 처리
        if (!isMoving)
        {
            Vector3 direction = Vector3.zero;

            if (Keyboard.current.wKey.isPressed)
                direction = Vector3.up;

            else if (Keyboard.current.sKey.isPressed)
                direction = Vector3.down;

            else if (Keyboard.current.aKey.isPressed)
                direction = Vector3.left;

            else if (Keyboard.current.dKey.isPressed)
                direction = Vector3.right;

            if (direction != Vector3.zero)
            {
                if (direction.y > 0)
                    anim.SetInteger("Side", 2);
                else if (direction.y < 0)
                    anim.SetInteger("Side", 0);
                else if (direction.x < 0)
                    anim.SetInteger("Side", 3);
                else if (direction.x > 0)
                    anim.SetInteger("Side", 1);

                Vector3 currentPos = new Vector3(
                    Mathf.Round(transform.position.x),
                    Mathf.Round(transform.position.y),
                    0
                );

                Vector3 targetPos = currentPos + direction;

                if (!GridManager.instance.IsWall(targetPos))
                {
                    targetPosition = targetPos;
                    StartCoroutine(Move());
                }
            }
        }

        // 키를 누르고 있는 동안 걷기 애니메이션 유지
        bool isKeyPressed =
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.dKey.isPressed;

        anim.SetBool("isWalking", isKeyPressed);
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

        transform.position = new Vector3(
            Mathf.Round(targetPosition.x),
            Mathf.Round(targetPosition.y),
            0
        );

        isMoving = false;
    }
}
