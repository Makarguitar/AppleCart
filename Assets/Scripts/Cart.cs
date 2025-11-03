using UnityEngine;

public class Cart : MonoBehaviour
{
    [SerializeField] float speed = 5;

    void Start()
    {
        
    }

    void Update()
    {
        float deltaX = speed * Input.GetAxis("Horizontal") * Time.deltaTime;
        gameObject.transform.position = new Vector2(gameObject.transform.position.x + deltaX, gameObject.transform.position.y);
    }
}
