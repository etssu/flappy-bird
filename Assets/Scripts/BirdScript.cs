using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float flapStrength = 2f;
    public LogicScript logic;
    public bool birdIsAlive = true;
    private Vector3 targetPosition;
    [SerializeField] private float moveSpeed = 3f;

    private float maxHeight;
    private float minHeight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        maxHeight = Camera.main.ScreenToWorldPoint(new Vector3(0, Screen.height, 0)).y;
        minHeight = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0)).y;
    }

    // Update is called once per frame
    void Update()
    {
        if (logic.gameStarted)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame && birdIsAlive)
            {
                rb.linearVelocity = Vector2.up * flapStrength;
            }


            if (transform.position.y > maxHeight || transform.position.y < minHeight)
            {
                logic.gameOver();
                birdIsAlive = false;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
    }

    public void startBird()
    {
        rb.simulated = true;
    }
}
