using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
//using System.Drawing;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] protected Vector2 movementVector;
    [SerializeField] protected float speed = 10;
    [SerializeField] protected bool isMoving = false;
    [SerializeField] protected Vector3 targetPos;

    [Header("Input Values")] 
    [SerializeField] protected float movementX;
    [SerializeField] protected float movementY;

    [Header("Physics Components")]
    [SerializeField] protected Rigidbody rb;

    [Header("Player Status")]
    [SerializeField] protected float Score=0;
    [SerializeField] protected TextMeshProUGUI PlayerScore;
    [SerializeField] protected GameObject WinText;

    [Header("Sound")]
    [SerializeField] protected AudioSource playSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        PlayerScore = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        WinText = GameObject.Find("WinCanva");
        WinText.SetActive(false);
        PlayerStatusText();
    }

    private void Update()
    {
        this.ClickMouse();
    }

    private void FixedUpdate()
    {
        this.PlayerRallKeyBroad();
        this.HandleMovementSound();
        this.PlayerRallClick();
    }

    void ClickMouse()
    {
        if (Pointer.current.press.isPressed)
        {
            Vector2 aimPosition = Pointer.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(aimPosition);
            this.NewA(ray);
        }
    }

    void NewA(Ray ray)
    {
        Debug.DrawRay(ray.origin, ray.direction * 50, Color.green);
        RaycastHit hit; // Define variable to hold ray cast hit information

        // Check if ray cast hits an object
        if (Physics.Raycast(ray, out hit))
        {
            if (LayerMask.LayerToName(hit.collider.gameObject.layer)=="Ground")
            {
                targetPos = hit.point; // Set target position
                isMoving = true; // Start player movement
            }
        }
        else
        {
            isMoving = false; // Stop player movement
        }
    }
    void OnMove(InputValue movementValue)
    {
        movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void PlayerRallKeyBroad()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY).normalized;
        rb.AddForce(movement * speed);
    }

    void PlayerRallClick()
    {
        if (isMoving)
        {
            // Move the player towards the target position
            Vector3 direction = targetPos - rb.position;
            direction.Normalize();
            rb.AddForce(direction * speed);
            if (Vector3.Distance(rb.position, targetPos) < 1f)
            {
                isMoving = false;
                rb.velocity = Vector3.zero;
            }
        }

    }

    void HandleMovementSound()
    {

        if (movementVector.sqrMagnitude > 0)
        {
            if (!playSound.isPlaying)
            {
                playSound.Play();
            }
        }
        else
        {
            playSound.Stop();
        }
    }

    void PlayerStatusText()
    {
        PlayerScore.text = "Score: " + Score.ToString();
        if (Score >= 2)
        {
            WinText.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Items"))
        {
            other.gameObject.SetActive(false);
            Score += 1;
            PlayerStatusText();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);
            WinText.gameObject.SetActive(true);
            WinText.GetComponent<TextMeshProUGUI>().text = "You Lose";
        }
    }
}
