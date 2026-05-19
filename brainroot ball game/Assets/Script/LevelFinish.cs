using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    [Header("Finish Settings")]
    public ParticleSystem finishParticles;
    private bool finishTriggered = false;

    void Start()
    {
        // Ensure collider is a trigger
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
        }
        else
        {
            GetComponent<Collider>().isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Player") || other.name.Contains("Player")) && !finishTriggered)
        {
            finishTriggered = true;
            
            // Spawn particles if available
            if (finishParticles != null)
            {
                Instantiate(finishParticles, transform.position, Quaternion.identity);
            }

            // Play finish animation
            StartCoroutine(FinishAnimation());
        }
    }

    IEnumerator FinishAnimation()
    {
        // Scale animation
        float duration = 0.5f;
        float elapsed = 0;
        Vector3 originalScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(originalScale, originalScale * 1.2f, elapsed / duration);
            yield return null;
        }

        Debug.Log("Level Finished!");
    }
}
