using UnityEngine;

[RequireComponent(typeof(Rigidbody))] // y3ni lazm ykon fe Rigidbody 3ala el GameObject 3shan el physics ye2dar yesaytar 3aleh
public class PlayerMover : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 6.5f; // sora3et el 7araka
    [SerializeField] float turnSmoothTime = 0.08f;   // wa2t el smoothing lma el player yelf (2a2al = aktar snap)
    [SerializeField] float inputDeadzone = 0.15f;    // 3shan yefilter ay input soghayar aw noise mn el stick/keyboard

    [Header("Camera (optional)")]
    [SerializeField] Transform cam; // law sabtaha fadya hay grab Camera.main lw mafeesh camera set manually

    Rigidbody rb;       // reference lel Rigidbody 3shan n7arek el player b el physics
    float yawVel;       // variable yestakhdem f el SmoothDampAngle 3shan el rotation
    Vector3 input;      // el direction ely el player dayes feh (men el input)
    Vector3 desiredDir; // el direction ely el player lazem yero7 feh (relative lel camera)



void Start()
{
    if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 5f))
    {
        Vector3 newPos = hit.point;
        newPos.y += GetComponent<CapsuleCollider>().height / 2f;
        transform.position = newPos;
    }
}


    void Awake()
    {
        rb = GetComponent<Rigidbody>(); // grab el Rigidbody men el GameObject
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; 
        // freeze el rotation 3ala el X w Z 3shan el player ma ye2lebsh lama yedrab 7aga

        if (!cam && Camera.main) cam = Camera.main.transform; 
        // law ma 3andnash camera set, khod el main camera automatically
    }

    void Update()
    {
        // 1) n2ra el input men el keyboard/controller (de mafesh physics feha)
        float h = Input.GetAxisRaw("Horizontal"); // el axis el af2y (A/D aw arrows)
        float v = Input.GetAxisRaw("Vertical");   // el axis el 3omodi (W/S aw arrows)
        Vector3 raw = new Vector3(h, 0f, v);      // na3mel vector men el input

        // el deadzone betshouf law el input soghayar aw noise, btesheluh
        input = (raw.magnitude < inputDeadzone) ? Vector3.zero : raw.normalized;

        // 2) n7awel el input yeb2a relative lel camera (3ala el ground bas - XZ plane)
        if (cam)
        {
            Vector3 fwd = cam.forward;  fwd.y = 0f;  fwd.Normalize(); // el forward bta3 el camera bas mn ghair el y
            Vector3 rgt = cam.right;    rgt.y = 0f;  rgt.Normalize(); // el right bta3 el camera
            desiredDir = (fwd * input.z + rgt * input.x); // n combine el forward w right b7asab el input
        }
        else
        {
            desiredDir = input; // law mafesh camera, khod el input 3ala el world direction
        }

        desiredDir = desiredDir.normalized; // normalize el direction 3shan yeb2a wa7ed el tool
    }

    void FixedUpdate()
    {
        // n2fel ay rotation physics momken ta3mel spin lel Rigidbody
        rb.angularVelocity = Vector3.zero;

        // law mafesh input, wa2ef el 7araka el af2ya bs (sieb el gravity 3ala el Y)
        if (desiredDir.sqrMagnitude < 0.0001f)
        {
            Vector3 vel = rb.linearVelocity; // el sora3a el 7alia
            vel.x = 0f; vel.z = 0f;          // wa2ef el 7araka el af2ya
            rb.linearVelocity = vel;
            return; // khlas, matkamlesh el movement
        }


        // 1) el rotation el smooth 3ala el Y axis 3ashan yebos el direction el sa7
        float currentYaw = rb.rotation.eulerAngles.y; // el rotation el 7ali 3ala el Y
        float targetYaw  = Mathf.Atan2(desiredDir.x, desiredDir.z) * Mathf.Rad2Deg; // el angle ely lazem yebos leha
        float smoothYaw  = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVel, turnSmoothTime); // smooth rotation
        Quaternion targetRot = Quaternion.Euler(0f, smoothYaw, 0f); // y7awel el angle le quaternion
        rb.MoveRotation(targetRot); // yapply el rotation b el Rigidbody (physics-safe)

        // 2) el movement el actual lel player (yemshi 2odam b 7asab el direction elly beyos leha)
        Vector3 move = targetRot * Vector3.forward * moveSpeed * Time.fixedDeltaTime; 
        rb.MovePosition(rb.position + move); // n7arek el player b el physics-safe move
    }
}
