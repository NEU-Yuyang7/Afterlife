using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BlackPlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.UpArrow)) v = 1f;
        else if (Input.GetKey(KeyCode.DownArrow)) v = -1f;

        if (Input.GetKey(KeyCode.RightArrow)) h = 1f;
        else if (Input.GetKey(KeyCode.LeftArrow)) h = -1f;

        Vector3 move = new Vector3(h, 0, v).normalized;
        rb.MovePosition(transform.position + move * moveSpeed * Time.deltaTime);
    }
}
