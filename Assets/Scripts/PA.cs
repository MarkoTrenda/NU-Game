using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PA : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    private Rigidbody2D _rigidbody2D;
    private float horizontalinput;
    private bool isJumpPressed;
    private Animator m_animator;

    // --- animation additions ---
    private SpriteRenderer m_spriteRenderer;
    private Sensor_HeroKnight m_groundSensor;   // child object "GroundSensor"
    private bool m_grounded;


    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();

        // --- animation additions ---
        m_animator = GetComponent<Animator>();
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_HeroKnight>();
    }

    // Update is called once per frame
    private void Update()
    {
        horizontalinput = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isJumpPressed = true;
        }
        Debug.Log("Horizontal Input: " + horizontalinput);

        // --- animation additions ---

        // Grounded bool (needed so Jump -> Fall -> Idle transitions can finish)
        if (!m_grounded && m_groundSensor.State())
        {
            m_grounded = true;
            m_animator.SetBool("Grounded", true);
        }
        if (m_grounded && !m_groundSensor.State())
        {
            m_grounded = false;
            m_animator.SetBool("Grounded", false);
        }

        // Face the direction of travel
        if (horizontalinput > 0.01f)
            m_spriteRenderer.flipX = false;
        else if (horizontalinput < -0.01f)
            m_spriteRenderer.flipX = true;

        // WALK animation (1 = Run/Walk, 0 = Idle)
        if (Mathf.Abs(horizontalinput) > Mathf.Epsilon)
            m_animator.SetInteger("AnimState", 1);
        else
            m_animator.SetInteger("AnimState", 0);

        // Vertical speed drives Jump -> Fall
        m_animator.SetFloat("AirSpeedY", _rigidbody2D.velocity.y);
    }
    private void FixedUpdate()
    {
        float x = horizontalinput * moveSpeed;
        float y = _rigidbody2D.velocity.y;
        _rigidbody2D.velocity = new Vector2(x, y);

        if (isJumpPressed)
        {
            _rigidbody2D.velocity = new Vector2(_rigidbody2D.velocity.x, jumpForce);

            // --- animation additions: JUMP animation ---
            m_animator.SetTrigger("Jump");
            m_animator.SetBool("Grounded", false);
            m_grounded = false;
            m_groundSensor.Disable(0.2f);

            isJumpPressed = false;
        }
    }
}
