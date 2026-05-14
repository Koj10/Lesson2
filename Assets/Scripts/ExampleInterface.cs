using UnityEngine;

public class ExampleInterface : MonoBehaviour
{
    public GameObject go; // Перетащите сюда объект (Куб, Сферу или Цилиндр)
    
    private IInteractable interactableObject;
    private bool isInRange = false;

    void Start()
    {
        if (go == null)
        {
            Debug.LogError("Объект go не назначен! Пожалуйста, перетащите объект в поле go в инспекторе.");
            return;
        }

        // Получаем компонент, реализующий IInteractable
        interactableObject = go.GetComponent<IInteractable>();
        
        if (interactableObject == null)
        {
            Debug.LogError($"Объект {go.name} не имеет компонента, реализующего IInteractable!");
        }
        else
        {
            Debug.Log($"ExampleInterface: Привязан к объекту {go.name}");
            Debug.Log($"Подсказка: {interactableObject.GetInteractionPrompt()}");
        }
    }

    void Update()
    {
        if (interactableObject == null) return;

        // Имитация входа в зону взаимодействия (например, при нажатии пробела)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isInRange)
            {
                isInRange = true;
                interactableObject.OnEnterInteractionZone();
            }
            else
            {
                isInRange = false;
                interactableObject.OnExitInteractionZone();
            }
        }

        // Взаимодействие по нажатию E, если мы в зоне
        if (Input.GetKeyDown(KeyCode.E) && isInRange)
        {
            interactableObject.Interact();
            // Обновляем отображение подсказки
            Debug.Log(interactableObject.GetInteractionPrompt());
        }
    }

    void OnGUI()
    {
        if (interactableObject != null && isInRange)
        {
            // Отображаем подсказку на экране
            GUI.Box(new Rect(Screen.width / 2 - 150, Screen.height - 100, 300, 50), 
                    interactableObject.GetInteractionPrompt());
        }
        
        // Отображаем инструкции
        GUI.Label(new Rect(10, 10, 300, 100), 
                  "Управление:\nПробел - вход/выход из зоны\nE - взаимодействие");
    }
}