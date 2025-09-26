
using UnityEngine.SceneManagement;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Update is called once per frame
    private readonly float speed = 5f;
    private readonly float sprint = 10f;
    public float xRange = 40f;
    public float zRange = 40f;
    public bool isSprinting = false;
    SoundManager audioManager;
    public static Vector3 lastPosition = Vector3.zero;
    void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<SoundManager>();
    }
    void Start()
    {
        if (lastPosition != Vector3.zero)
        {
            transform.position = lastPosition;
        }
        else
        {
            lastPosition = transform.position;
        }
    }
    void Update()
    {
        float horizontalAxis = Input.GetAxis("Horizontal");
        float verticalAxis = Input.GetAxis("Vertical");
        isSprinting = Input.GetKey(KeyCode.LeftShift);
        float value = isSprinting ? sprint : speed;
        Vector3 movement = new Vector3(horizontalAxis, 0f, verticalAxis) * value * Time.deltaTime;
        transform.Translate(movement, Space.World);
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -xRange, xRange), 0f, Mathf.Clamp(transform.position.z, -zRange, zRange));
    }
    private void OnCollisionEnter(Collision other)
    {
        
        if (other.gameObject.CompareTag("Obstacles"))
        {
            SceneManager.LoadScene("GameOverScene");
            audioManager.PlaySFX(audioManager.gameOver);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            SceneManager.LoadScene("WinScene");
            audioManager.PlaySFX(audioManager.winSound);
        }
        if (other.CompareTag("CheckPoint"))
        {
            lastPosition = other.transform.position;
            audioManager.PlaySFX(audioManager.checkPoint);
        }
    }
}
