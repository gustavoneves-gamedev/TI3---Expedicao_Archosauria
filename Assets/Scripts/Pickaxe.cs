using UnityEngine;

public class Pickaxe : MonoBehaviour
{

    public float speed = 1f;

    Vector3 defaultPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defaultPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Mathf.Sin(Time.time) * speed * Time.deltaTime;
    }
}
