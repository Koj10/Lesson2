using UnityEngine;

public class SphereInteractable : MonoBehaviour, IInteractable
{
    private Vector3 originalScale;
    private bool isExpanded = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void Interact()
    {
        Debug.Log("Сфера: Взаимодействие!");
        
        // Изменяем размер сферы при взаимодействии
        if (!isExpanded)
        {
            transform.localScale = originalScale * 1.5f;
            isExpanded = true;
            Debug.Log("Сфера: Увеличена");
        }
        else
        {
            transform.localScale = originalScale;
            isExpanded = false;
            Debug.Log("Сфера: Возвращена к исходному размеру");
        }
    }

    public string GetInteractionPrompt()
    {
        return $"Нажмите E, чтобы {(isExpanded ? "уменьшить" : "увеличить")} Сферу";
    }

    public void OnEnterInteractionZone()
    {
        Debug.Log("Сфера: Игрок рядом!");
        // Вращаем сферу при приближении
    }

    public void OnExitInteractionZone()
    {
        Debug.Log("Сфера: Игрок ушел");
    }

    void Update()
    {
        // Вращение сферы если она увеличена
        if (isExpanded)
        {
            transform.Rotate(Vector3.up, 45 * Time.deltaTime);
        }
    }
}