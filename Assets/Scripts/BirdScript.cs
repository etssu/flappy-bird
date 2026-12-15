using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float flapStrength = 2f;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public bool birdPlaced = false;
    private bool birdCanMove = false;
    private Vector3 targetPosition;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private AudioManager audioManager;
    private GameObject currentSkinVisual;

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
        targetPosition = new Vector3(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (birdCanMove && !birdPlaced)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                birdPlaced = true;
                rb.simulated = true;
            }
        }
        
        if (logic.gameStarted && birdPlaced && birdIsAlive)
        {
            if ((Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame) && birdIsAlive)
            {
                rb.linearVelocity = Vector2.up * flapStrength;
                audioManager.PlayFlap();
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
        audioManager.PlayCollision();
        logic.gameOver();
        birdIsAlive = false;
    }

    public void startBird()
    {
        birdCanMove = true;
    }


    public void ApplySkin(GameObject skinPrefab)
    {
        // Remove previous skin
        if (currentSkinVisual != null)
        {
            Destroy(currentSkinVisual);
        }

        // Hide original bird visuals
        GetComponent<SpriteRenderer>().enabled = false;

        Animator originalAnimator = GetComponent<Animator>();
        if (originalAnimator != null)
        {
            originalAnimator.enabled = false;
        }

        // Create new skin as a child
        currentSkinVisual = Instantiate(skinPrefab, transform, false);

        currentSkinVisual.transform.localPosition = Vector3.zero;
        currentSkinVisual.transform.localRotation = Quaternion.identity;

        // Disable gameplay scripts
        BirdScript visualBird = currentSkinVisual.GetComponent<BirdScript>();
        if (visualBird != null)
        {
            visualBird.enabled = false;
        }

        // Disable physics
        Rigidbody2D visualRb = currentSkinVisual.GetComponent<Rigidbody2D>();
        if (visualRb != null)
        {
            visualRb.simulated = false;
        }

        // Disable colliders
        Collider2D[] colliders = currentSkinVisual.GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }
    }

}
