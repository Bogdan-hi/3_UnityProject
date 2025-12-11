using System.Collections.Generic;
using UnityEngine;

public class ExampleComponent : MonoBehaviour
{
    // Поля с базовыми типами
    public int intValue;
    public float floatValue;
    public bool boolValue;
    public string stringValue;

    public Vector3 vectorValue;
    public Color colorValue;

    // Поле с коллекцией
    public List<string> items = new List<string>();

    // Поле с ссылкой на другой компонент
    public ExampleComponent otherComponent;

    // Префаб, который нужно разместить после первого кадра
    public GameObject prefabToSpawn;

    private bool _spawned;

    private void Update()
    {
        // Размещаем префаб после первого кадра
        if (!_spawned && prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, transform.position + Vector3.right * 2f, Quaternion.identity);
            _spawned = true;
        }
    }
}
