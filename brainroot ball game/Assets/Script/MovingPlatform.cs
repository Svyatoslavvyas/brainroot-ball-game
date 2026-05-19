using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Platform Movement")]
    public Vector3 targetPosition;
    public float moveSpeed = 3f;
    public float pauseDuration = 1f;
    
    private Vector3 startPosition;
    private Vector3 currentTarget;
    private bool isMoving = true;

    void Start()
    {
        startPosition = transform.position;
        currentTarget = targetPosition;
    }

    void Update()
    {
        if (isMoving)
        {
            // Move towards target
            Vector3 direction = (currentTarget - transform.position).normalized;
            float distance = Vector3.Distance(transform.position, currentTarget);
            
            if (distance > 0.1f)
            {
                transform.position += direction * moveSpeed * Time.deltaTime;
            }
            else
            {
                // Switch target
                StartCoroutine(PauseAndSwitch());
            }
        }
    }

    IEnumerator PauseAndSwitch()
    {
        isMoving = false;
        yield return new WaitForSeconds(pauseDuration);
        
        // Switch between start and target
        currentTarget = currentTarget == targetPosition ? startPosition : targetPosition;
        isMoving = true;
    }

    void OnDrawGizmosSelected()
    {
        // Draw path in editor
        if (startPosition == Vector3.zero)
            startPosition = transform.position;
            
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startPosition, targetPosition);
        Gizmos.DrawWireSphere(targetPosition, 0.3f);
    }

    // Player stays on platform when moving
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.name.Contains("Player"))
        {
            collision.gameObject.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.name.Contains("Player"))
        {
            collision.gameObject.transform.SetParent(null);
        }
    }
}
