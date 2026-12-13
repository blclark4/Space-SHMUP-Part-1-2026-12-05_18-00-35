using UnityEngine;
using UnityEngine.InputSystem;

public class Hero : MonoBehaviour
{

    static public Hero S { get; private set; }  // Singleton property    // a

    private InputSystem_Actions controls;

    [Header("Inscribed")]
    // These fields control the movement of the ship
    public float speed = 30;
    public float rollMult = -45;
    public float pitchMult = 30;

    [Header("Dynamic")]
    [Range(0, 4)]
    public float shieldLevel = 1;                                       // b

    private Vector2 motion = Vector2.zero;

    private void Awake()
    {
        if (S == null)
        {
            S = this;  // Set the singleton only if it's null          // c
        } else
        {
            Debug.LogError("Hero.Awake() - Attempted to assign second Hero.S!");
        }
        
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 move = controls.Player.Move.ReadValue<Vector2>();
        Debug.Log(move);

        motion = Vector2.MoveTowards(motion, move, 5f * Time.deltaTime);

        // Pull in information from the Input class
        float hAxis = motion.x;                      // d
        float vAxis = motion.y;                        // d

        // Change transform.position based on the axes
        Vector3 pos = transform.position;
        pos.x += hAxis * speed * Time.deltaTime;
        pos.y += vAxis * speed * Time.deltaTime;
        transform.position = pos;

        // Rotate the ship to make it feel more dynamic                 // e
        transform.rotation = Quaternion.Euler(vAxis * pitchMult, hAxis * rollMult, 0);
    }
}
