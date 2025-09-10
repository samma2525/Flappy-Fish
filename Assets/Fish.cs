using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Fish : MonoBehaviour
{
    public float flapForce = 5f;
    public float rotationSpeed = 5f;
    public Vector3 flapAngle = new Vector3(0, 0, 3);
    public Vector3 fallAngle = new Vector3(0, 0, -90);
    public AudioClip hitSound;
    public AudioClip pointSound;
    public UIManager uiManager;
    public TextMeshProUGUI scoreText;

    private Rigidbody2D rb;
    private Quaternion flapRotation;
    private Quaternion fallRotation;
    private AudioSource audioSource;
    private int score;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        flapRotation = Quaternion.Euler(flapAngle);
        fallRotation = Quaternion.Euler(fallAngle);
        scoreText.text = "0";
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * flapForce;
            transform.rotation = flapRotation;
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, fallRotation, rotationSpeed * Time.deltaTime);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.PlayOneShot(hitSound);
        uiManager.endScreen.SetActive(true);

    }
    private void LoadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Score")
        {
            audioSource.PlayOneShot(pointSound);
            score++;
            scoreText.text = score.ToString();
        }
    }
}
