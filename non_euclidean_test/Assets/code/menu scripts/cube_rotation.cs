using UnityEngine;

public class cube_rotation : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float y_speed;


    void Update()
    {
        float rotation = speed * Time.deltaTime;
        transform.Rotate(new Vector3(rotation, y_speed * Time.deltaTime, rotation));
    }
}
