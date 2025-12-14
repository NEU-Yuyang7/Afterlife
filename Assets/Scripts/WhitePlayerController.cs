using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WhitePlayerController : MonoBehaviour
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

        if (Input.GetKey(KeyCode.W)) v = 1f;
        else if (Input.GetKey(KeyCode.S)) v = -1f;

        if (Input.GetKey(KeyCode.D)) h = 1f;
        else if (Input.GetKey(KeyCode.A)) h = -1f;

        Vector3 move = new Vector3(h, 0, v).normalized;
        rb.MovePosition(transform.position + move * moveSpeed * Time.deltaTime);
    }
}
