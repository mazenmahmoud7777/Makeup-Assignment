using UnityEngine;

public class AnimSpeedFromPosition : MonoBehaviour
{
    [SerializeField] Transform root;   // PlayerRoot (the moving object)
    [SerializeField] Animator anim;
    Vector3 lastPos;

    void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();
        if (!root) root = transform.parent;
        lastPos = root.position;
    }

    void Update()
    {
        Vector3 d = root.position - lastPos;
        d.y = 0f;
        float speed = d.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        anim.SetFloat("Speed", speed);
        lastPos = root.position;
    }
}
