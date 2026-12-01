using System.Collections;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
    public int maxJumps = 2;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    [Header("UI / Objects")]
    public GameObject gameoverscreen;
    public GameObject troli;
    public GameObject kneqta;
    public GameObject cxenze;
    public GameObject dzagloba;
    public GameObject troleri;
    public GameObject lvlovera;
    public GameObject cutscene;
    public GameObject cutscene2;
    public GameObject morchaa;
    public GameObject mainmusika;
    public GameObject meoremusika;
    public GameObject reklama;
    public GameObject magaridartymavoice;
    public GameObject raogang;
    public GameObject ertichemitreki;
    public GameObject aikunti;


    public ParticleSystem deathParticles;

    private Rigidbody2D rb;
    private Animator anim;
    private Checkpoint currentCheckpoint;
    private Animator troliAnim;

    private float moveInput;
    private int mobileMoveInput = 0;

    private bool canMove = true;
    private bool isDead = false;
    private bool isGrounded = false;

    public bool useGame1 = false;

    private int jumpCount = 0;
    private Vector2 checkpointPosition;

    private readonly Vector3 rightScale = new Vector3(0.6f, 0.6f, 1f);
    private readonly Vector3 leftScale = new Vector3(-0.6f, 0.6f, 1f);
    private int deathCount = 0;

    public AdTimer adTimer;

    public MusicManager musicManager;

    public AudioSource checkpointSound;

    public miwa grounda;
    void Awake()
    {
        Application.targetFrameRate = 60;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;

        if (troli != null)
            troliAnim = troli.GetComponent<Animator>();
    }

    void Start()
    {
        // 🔥 Load useGame1 from PlayerPrefs
        int savedLevel = PlayerPrefs.GetInt("UseGame1", 0);

        useGame1 = savedLevel >= 1;

        anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

        LoadCheckpoint();
        rb.position = checkpointPosition;
    }

    void Update()
    {
        if (!canMove) return;

        HandleInput();
        HandleAnimation();
        HandleJump();
    }

    void FixedUpdate()
    {        if (!canMove) return;

        CheckGround();
        MovePlayer();
    }

    void HandleInput()
    {
        float keyboardInput = Input.GetAxisRaw("Horizontal");
        moveInput = keyboardInput != 0 ? keyboardInput : mobileMoveInput;

        if (moveInput > 0)
            transform.localScale = rightScale;
        else if (moveInput < 0)
            transform.localScale = leftScale;
    }

    void HandleAnimation()
    {
        bool running = moveInput != 0 && isGrounded;
        bool jumpState = !isGrounded;

        anim.SetBool("jump", jumpState);
        anim.SetBool("run", running);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            Jump();
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (isGrounded && rb.linearVelocity.y <= 0)
        {
            jumpCount = 0;
        }
    }

    void MovePlayer()
    {
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void Jump()
    {
        jumpCount++;
        isGrounded = false;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    public void JumpButton()
    {
        if (canMove && jumpCount < maxJumps)
            Jump();
    }

    public void MoveLeftDown() => mobileMoveInput = -1;
    public void MoveRightDown() => mobileMoveInput = 1;
    public void MoveButtonUp() => mobileMoveInput = 0;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isDead && collision.collider.CompareTag("killer"))
        {
            Die();
        }

        if (collision.gameObject.CompareTag("meorelvl"))
        {
            useGame1 = true;

            // 💾 SAVE TO PLAYERPREFS
            musicManager.PlaySpecialTrack();

            PlayerPrefs.SetInt("UseGame1", 1);

            PlayerPrefs.Save();
        }
        if (collision.gameObject.CompareTag("MovingPlatform"))
        {
            transform.SetParent(collision.transform);

        }
        if (collision.gameObject.CompareTag("mesamelvl"))
        {
            PlayerPrefs.SetInt("UseGame1", 2);
            PlayerPrefs.Save();
        }
        if (collision.gameObject.CompareTag("ground2"))
        {
            rb.gravityScale = 1f;
        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("MovingPlatform"))
        {
            transform.SetParent(null);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch (collision.tag)
        {
            case "groundkiller":
                Die();
                break;

            case "troleri":
                if (troliAnim != null)
                    troliAnim.SetBool("trolistart", true);
                break;

            case "checkpoint":
                Checkpoint newCheckpoint = collision.GetComponent<Checkpoint>();

                if (newCheckpoint != null && newCheckpoint != currentCheckpoint)
                {
                    SetCheckpoint(collision.transform.position);
                    currentCheckpoint = newCheckpoint;

                    if (checkpointSound != null)
                        checkpointSound.Play();
                }
                break;

            case "koneqti":
                kneqta.SetActive(true);
                break;

            case "cxenze":
                cxenze.SetActive(true);
                break;

            case "dzaglobaa":
                dzagloba.SetActive(true);
                break;

            case "trol":
                troleri.SetActive(true);
                break;

            case "lvlover":
                StartCoroutine(LevelFinished());
                break;

            case "cutebi":
                StartCoroutine(cutscenebi());
                Destroy(collision.gameObject);
                break;
            case "dasasruli":
                StartCoroutine(morcha());
                break;
            case "magari":
                magaridartymavoice.SetActive(true);
                break;
            case "rao":
                raogang.SetActive(true);
                break;
            case "mesamealvl":
                StartCoroutine(LevelFinished2());
                break;
            case "erti":
                ertichemitreki.SetActive(true);
                break;
            case "aikuntebi":
                aikunti.SetActive(true);
                break;
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        canMove = false;

        deathCount++;

        rb.constraints = RigidbodyConstraints2D.None;

        if (deathParticles != null)
        {
            deathParticles.transform.position = transform.position;
            deathParticles.Play();
        }

        StartCoroutine(GameOver());
        
    }

    IEnumerator GameOver()
    {
        yield return new WaitForSeconds(1f);
        miwa[] grounds = FindObjectsByType<miwa>(FindObjectsSortMode.None);

        foreach (miwa ground in grounds)
        {
            ground.ResetGround();
        }

        Respawn();

    }

    IEnumerator LevelFinished()
    {
        lvlovera.SetActive(true);

        ResetCheckpoint();

        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene("Game1");
    }
    IEnumerator LevelFinished2()
    {
        morchaa.SetActive(true);

        ResetCheckpoint();

        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene("Game2");
    }
    IEnumerator morcha()
    {
        morchaa.SetActive(true);

        ResetCheckpoint();
        useGame1 = false;

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("EndScene");
    }

    public void Respawn()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        rb.position = checkpointPosition;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        isDead = false;
        canMove = true;
        isGrounded = false;
        jumpCount = 0;

        anim.SetBool("jump", false);
        anim.SetBool("run", false);

        gameoverscreen.SetActive(false);
    }

    public void SetCheckpoint(Vector2 newCheckpoint)
    {
        checkpointPosition = newCheckpoint;

        PlayerPrefs.SetFloat("CheckpointX", checkpointPosition.x);
        PlayerPrefs.SetFloat("CheckpointY", checkpointPosition.y);

    }

    void LoadCheckpoint()
    {
        if (PlayerPrefs.HasKey("CheckpointX") &&
            PlayerPrefs.HasKey("CheckpointY"))
        {
            checkpointPosition = new Vector2(
                PlayerPrefs.GetFloat("CheckpointX"),
                PlayerPrefs.GetFloat("CheckpointY")
            );
        }
        else
        {
            checkpointPosition = rb.position;
        }
    }

    public void ResetCheckpoint()
    {
        PlayerPrefs.DeleteKey("CheckpointX");
        PlayerPrefs.DeleteKey("CheckpointY");
    }

    public void RestartLevel()
    {
        ResetCheckpoint();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseOn() => gameoverscreen.SetActive(true);
    public void PauseOff() => gameoverscreen.SetActive(false);

    public void GoFullscreen()
    {
        Screen.fullScreen = true;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    void OnBecameInvisible()
    {
        if (anim != null)
            anim.enabled = false;

        if (troliAnim != null)
            troliAnim.enabled = false;
    }

    void OnBecameVisible()
    {
        if (anim != null)
            anim.enabled = true;

        if (troliAnim != null)
            troliAnim.enabled = true;
    }

    IEnumerator cutscenebi()
    {
        this.enabled = false;
        anim.SetBool("run", false);

        yield return new WaitForSeconds(3);
        cutscene.SetActive(true);

        yield return new WaitForSeconds(5);
        cutscene.SetActive(false);

        cutscene2.SetActive(true);

        yield return new WaitForSeconds(5);
        cutscene2.SetActive(false);

        this.enabled = true;
    }
    public void PurchaseCheckpoint()
    {
        if (currentCheckpoint == null)
            return;

        if (currentCheckpoint.nextCheckpoint == null)
            return;

        SetCheckpoint(currentCheckpoint.nextCheckpoint.position);

        rb.position = currentCheckpoint.nextCheckpoint.position;
        transform.position = currentCheckpoint.nextCheckpoint.position;
        rb.linearVelocity = Vector2.zero;
    }
    public void ResetPlayerData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        SceneManager.LoadScene("Loading");

    }
}