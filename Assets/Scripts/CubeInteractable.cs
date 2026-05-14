using UnityEngine;

public class CubeInteractable : MonoBehaviour, IInteractable
{
    private Renderer cubeRenderer;
    private int interactionCount = 0;

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
        if (cubeRenderer == null)
            cubeRenderer = GetComponentInChildren<Renderer>();
    }

    public void Interact()
    {
        interactionCount++;
        Debug.Log($"Куб: Взаимодействие #{interactionCount}");
        
        // Меняем цвет при взаимодействии
        Color newColor = new Color(Random.value, Random.value, Random.value);
        cubeRenderer.material.color = newColor;
        
        // Анимация увеличения
        transform.localScale += Vector3.one * 0.1f;
    }

    public string GetInteractionPrompt()
    {
        return $"Нажмите E, чтобы взаимодействовать с Кубом (интеракций: {interactionCount})";
    }

    public void OnEnterInteractionZone()
    {
        Debug.Log("Куб: Игрок вошел в зону взаимодействия");
        cubeRenderer.material.color = Color.yellow;
    }

    public void OnExitInteractionZone()
    {
        Debug.Log("Куб: Игрок покинул зону взаимодействия");
        cubeRenderer.material.color = Color.white;
    }
}