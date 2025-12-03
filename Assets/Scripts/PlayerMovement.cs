using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float sprintMultiplier = 1.5f;
    public float mouseSensitivity = 300f;

    [Header("Ambient Sounds - Outside Water")]
    public AudioSource outsideLoop1;
    public AudioSource outsideLoop2;

    [Header("Underwater Ambient Loop")]
    public AudioSource underwaterAmbience;

    [Header("Underwater Motor Loop (moves only)")]
    public AudioSource underwaterMotorLoop;

    [Header("Enter Water Sounds (One-shot)")]
    public AudioSource enterWater1;
    public AudioSource enterWater2;

    [Header("Exit Water Sounds (One-shot)")]
    public AudioSource exitWater1;
    public AudioSource exitWater2;

    private Rigidbody rb;
    private Transform cam;

    private float rotX;
    private bool isUnderwater = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        cam = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;

        // Al iniciar: sonar ambiente exterior
        PlayOutsideLoops();
        StopUnderwaterAll();
    }

    void Update()
    {
        RotateCamera();
        HandleUnderwaterMotor();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    // ------------------------------------------------------------
    // CONTROL DE CÁMARA
    // ------------------------------------------------------------
    void RotateCamera()
    {
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotX -= my;
        rotX = Mathf.Clamp(rotX, -80f, 80f);

        cam.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        transform.Rotate(Vector3.up * mx);
    }

    // ------------------------------------------------------------
    // MOVIMIENTO
    // ------------------------------------------------------------
    void MovePlayer()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        float speed = moveSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
            speed *= sprintMultiplier;

        Vector3 dir = cam.forward * z + cam.right * x;

        if (isUnderwater)
        {
            rb.useGravity = false;
            rb.linearVelocity = dir.normalized * speed;
        }
        else
        {
            dir.y = 0;
            rb.useGravity = true;

            Vector3 targetVel = dir.normalized * speed;
            rb.linearVelocity = new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z);
        }
    }

    // ------------------------------------------------------------
    // MOTOR BAJO EL AGUA (SUENA SOLO SI TE MUEVES)
    // ------------------------------------------------------------
    void HandleUnderwaterMotor()
    {
        if (!isUnderwater || underwaterMotorLoop == null)
        {
            if (underwaterMotorLoop != null && underwaterMotorLoop.isPlaying)
                underwaterMotorLoop.Stop();
            return;
        }

        Vector3 horizontalVel = rb.linearVelocity;
        horizontalVel.y = 0;

        bool isMoving = horizontalVel.magnitude > 0.2f;

        if (isMoving)
        {
            if (!underwaterMotorLoop.isPlaying)
                underwaterMotorLoop.Play();
        }
        else
        {
            if (underwaterMotorLoop.isPlaying)
                underwaterMotorLoop.Stop();
        }
    }

    // ------------------------------------------------------------
    // TRIGGERS DE AGUA
    // ------------------------------------------------------------
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Water") || isUnderwater) return;
        
        Debug.Log("ENTRÓ AL AGUA");
        isUnderwater = true;

        StopOutsideLoops();

        enterWater1?.Play();
        enterWater2?.Play();

        Invoke(nameof(PlayUnderwaterAmbience), 0.5f);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Water") || !isUnderwater) return;

        isUnderwater = false;

        StopUnderwaterAll();

        exitWater1?.Play();
        exitWater2?.Play();

        Invoke(nameof(PlayOutsideLoops), 0.5f);
    }

    // ------------------------------------------------------------
    // CONTROL AUDIO FUERA DEL AGUA
    // ------------------------------------------------------------
    void PlayOutsideLoops()
    {
        if (outsideLoop1 != null && !outsideLoop1.isPlaying) outsideLoop1.Play();
        if (outsideLoop2 != null && !outsideLoop2.isPlaying) outsideLoop2.Play();
    }

    void StopOutsideLoops()
    {
        outsideLoop1?.Stop();
        outsideLoop2?.Stop();
    }

    // ------------------------------------------------------------
    // CONTROL AUDIO DENTRO DEL AGUA
    // ------------------------------------------------------------
    void PlayUnderwaterAmbience()
    {
        if (underwaterAmbience != null && !underwaterAmbience.isPlaying)
            underwaterAmbience.Play();
    }

    void StopUnderwaterAll()
    {
        underwaterAmbience?.Stop();
        underwaterMotorLoop?.Stop();
    }

    public void StopAllPlayerSounds()
{
        // Ambientes fuera del agua
        outsideLoop1?.Stop();
        outsideLoop2?.Stop();

        // Ambientes dentro del agua
        underwaterAmbience?.Stop();
        underwaterMotorLoop?.Stop();

        // One-shot de entrar/salir (por si se lanzaron)
        enterWater1?.Stop();
        enterWater2?.Stop();
        exitWater1?.Stop();
        exitWater2?.Stop();

        Debug.Log(">>> TODOS LOS SONIDOS DEL PLAYER SE HAN DETENIDO <<<");
}
}
