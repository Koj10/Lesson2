using UnityEngine;

public class CylinderInteractable : MonoBehaviour, IInteractable
{
    private float rotationSpeed = 0f;
    private bool isRotating = false;

    public void Interact()
    {
        Debug.Log("Цилиндр: Взаимодействие!");
        
        if (!isRotating)
        {
            rotationSpeed = 180f;
            isRotating = true;
            Debug.Log("Цилиндр: Начинает вращаться");
        }
        else
        {
            rotationSpeed = 0f;
            isRotating = false;
            Debug.Log("Цилиндр: Останавливается");
        }
    }

    public string GetInteractionPrompt()
    {
        return $"Нажмите E, чтобы {(isRotating ? "остановить" : "запустить")} вращение Цилиндра";
    }

    public void OnEnterInteractionZone()
    {
        Debug.Log("Цилиндр: Приближение игрока");
        // Меняем материал при приближении
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
            renderer.material.color = Color.cyan;
    }

    public void OnExitInteractionZone()
    {
        Debug.Log("Цилиндр: Игрок отошел");
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
            renderer.material.color = Color.gray;
    }

    void Update()
    {
        if (isRotating)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
}