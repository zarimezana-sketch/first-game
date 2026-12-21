using UnityEngine;

// создаёт бесшовный прокручиваемый слой фона из двух одинаковых по ширине частей
public class ScrollingBackgroundLayer : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 1f; // скорость движения фона влево 
    [SerializeField] private float tileWidth = 0f; // ширина одной части
    [SerializeField] private Transform partA; // 1 часть
    [SerializeField] private Transform partB; // 2 часть

    private float startXA; // начальная координата X для partA
    private float startXB; // начальная координата X для partB

    private void Start() // проверяет ссылки, вычисляет ширину тайла и запоминает стартовые позиции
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

    private void Update() // двигает оба куска влево и зацикливает их при сдвиге на tileWidth
    {
        if (tileWidth <= 0f || partA == null || partB == null) return;

        // unscaledDeltaTime заставляет фон двигаться даже при Time.timeScale = 0 
        float step = scrollSpeed * Time.unscaledDeltaTime;
        partA.position += Vector3.left * step;
        partB.position += Vector3.left * step;

        // когда partA уехал на ширину одного тайла, возвращает оба куска на старт без разрыва
        if (partA.position.x <= startXA - tileWidth)
        {
            partA.position = new Vector3(startXA, partA.position.y, partA.position.z);
            partB.position = new Vector3(startXB, partB.position.y, partB.position.z);
        }
    }
}
