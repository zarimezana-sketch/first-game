using UnityEngine;

public class ScrollingBackgroundLayer : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 1f;
    [SerializeField] private float tileWidth = 0f; // если 0 — возьмёт ширину partA сам
    [SerializeField] private Transform partA;
    [SerializeField] private Transform partB;

    private float startXA;
    private float startXB;

    private void Start()
    {
        if (partA == null || partB == null)
        {
            enabled = false;
            return;
        }

        if (tileWidth <= 0f)
        {
            SpriteRenderer srA = partA.GetComponent<SpriteRenderer>();
            if (srA != null)
            {
                tileWidth = srA.bounds.size.x;
            }
        }

        startXA = partA.position.x;
        startXB = partB.position.x;
    }

    private void Update()
    {
        if (tileWidth <= 0f || partA == null || partB == null) return;

        float step = scrollSpeed * Time.unscaledDeltaTime;
        partA.position += Vector3.left * step;
        partB.position += Vector3.left * step;

        if (partA.position.x <= startXA - tileWidth)
        {
            partA.position = new Vector3(startXA, partA.position.y, partA.position.z);
            partB.position = new Vector3(startXB, partB.position.y, partB.position.z);
        }
    }
}