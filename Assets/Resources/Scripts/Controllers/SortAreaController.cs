using UnityEngine;

public class SortAreaController : MonoBehaviour
{
    private SpriteRenderer playerSpriteRenderer;

    private int originalSortingOrder;
    private bool isPlayerInside;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || isPlayerInside)
            return;

        playerSpriteRenderer = other.GetComponent<SpriteRenderer>();

        if (playerSpriteRenderer != null)
        {
            originalSortingOrder = playerSpriteRenderer.sortingOrder;
            playerSpriteRenderer.sortingOrder = originalSortingOrder - 1;
        }

        isPlayerInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || !isPlayerInside)
            return;

        if (playerSpriteRenderer != null)
            playerSpriteRenderer.sortingOrder = originalSortingOrder;

        playerSpriteRenderer = null;
        isPlayerInside = false;
    }
}