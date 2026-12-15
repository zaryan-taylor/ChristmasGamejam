using UnityEngine;


public class Playermovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            float horizontal = 0f;
            horizontal += 5f;
            transform.Translate(new Vector3(horizontal * Time.deltaTime, 0, 0));
        }

        if (Input.GetKey(KeyCode.A))
        {
            float horizontal = 0f;
            horizontal -= 5f;
            transform.Translate(new Vector3(horizontal * Time.deltaTime, 0, 0));
        }

        if (Input.GetKey(KeyCode.W))
        {
            float vertical = 1f;
            vertical += 5f;
            transform.Translate(new Vector3(0, vertical * Time.deltaTime, 0));
        }

    }
}



