using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    [SerializeField] private float spawnRate = 2;
    private float timer = 0;
    [SerializeField] private float heightOffset = 7;
    private LogicScript logic;
    private BirdScript birdLogic;
    private bool firstPipeSpawned = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        birdLogic = GameObject.FindGameObjectWithTag("Bird").GetComponent<BirdScript>();

    }

    // Update is called once per frame
    void Update()
    {
        if (logic.gameStarted && birdLogic.birdPlaced)
        {
            if (!firstPipeSpawned)
            {
                spawnPipe();
                firstPipeSpawned = true;
                timer = 0;
            }
            else
            {
                if (timer < spawnRate)
                {
                    timer += Time.deltaTime;
                }
                else
                {
                    spawnPipe();

                    timer = 0;
                }
            }
        }
    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
