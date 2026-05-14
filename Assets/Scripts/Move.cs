using UnityEngine;

[System.Serializable]
public struct VectorXYZ
{
    public float x;
    public float y;
    public float z;

    // Конструктор
    public VectorXYZ(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    // Метод, возвращающий длину вектора
    public float Length()
    {
        return Mathf.Sqrt(x * x + y * y + z * z);
    }

    // Метод, возвращающий единичный вектор (нормализованный)
    public VectorXYZ Normalized()
    {
        float len = Length();
        if (len == 0) return new VectorXYZ(0, 0, 0);
        return new VectorXYZ(x / len, y / len, z / len);
    }

    // Метод, возвращающий скалярное произведение с другим вектором
    public float Dot(VectorXYZ other)
    {
        return this.x * other.x + this.y * other.y + this.z * other.z;
    }

    // Метод, возвращающий векторное произведение
    public VectorXYZ Cross(VectorXYZ other)
    {
        return new VectorXYZ(
            this.y * other.z - this.z * other.y,
            this.z * other.x - this.x * other.z,
            this.x * other.y - this.y * other.x
        );
    }

    // Переопределение ToString для удобства
    public override string ToString()
    {
        return $"({x}, {y}, {z})";
    }
}

public class Move : MonoBehaviour
{
    void Start()
    {
        // Демонстрация работы структуры VectorXYZ
        VectorXYZ v1 = new VectorXYZ(3, 4, 0);
        VectorXYZ v2 = new VectorXYZ(1, 2, 3);

        Debug.Log($"=== Сравнение VectorXYZ и Unity Vector3 ===");
        Debug.Log($"Вектор v1: {v1}");
        Debug.Log($"Длина вектора v1 (своя): {v1.Length()}");
        Debug.Log($"Длина вектора v1 (Unity): {new Vector3(3, 4, 0).magnitude}");
        
        Debug.Log($"Нормализованный v1 (своя): {v1.Normalized()}");
        Debug.Log($"Нормализованный v1 (Unity): {new Vector3(3, 4, 0).normalized}");
        
        Debug.Log($"Скалярное произведение v1·v2 (своя): {v1.Dot(v2)}");
        Debug.Log($"Скалярное произведение v1·v2 (Unity): {Vector3.Dot(new Vector3(3,4,0), new Vector3(1,2,3))}");
        
        Debug.Log($"Векторное произведение v1×v2 (своя): {v1.Cross(v2)}");
        Debug.Log($"Векторное произведение v1×v2 (Unity): {Vector3.Cross(new Vector3(3,4,0), new Vector3(1,2,3))}");
    }
}