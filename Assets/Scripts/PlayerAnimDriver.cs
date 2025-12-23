using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimDriver : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    Animator anim;
    Vector3 lastPos;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (!rb) rb = GetComponentInParent<Rigidbody>();
        lastPos = rb.position;
    }

    void Update()
    {
        if (!anim || !rb) return;

        Vector3 delta = rb.position - lastPos;
        delta.y = 0f;
        float speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);

        anim.SetFloat("Speed", speed);
        lastPos = rb.position;
    }


    
}
