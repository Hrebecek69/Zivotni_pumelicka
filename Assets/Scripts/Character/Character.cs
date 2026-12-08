
using System.Collections;
using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] public int hp;
    [SerializeField] public int dmg;
    [SerializeField] public float attackSpeed;
    [SerializeField] public float searchSpeed;
    [SerializeField] public int xpLevel;
    [SerializeField] public int treasureFindChance;

    [Header("Movement")]
    [SerializeField] private float movementSpeed = 3f;

    public IEnumerator MoveTo(Vector3 targetPosition)
    {
        // Zachováme výšku postavy
        targetPosition.y = transform.position.y;

        while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                movementSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;
    }
}
