using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class NPCController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 5f;
    public float jumpForce = 5f;
    public float stoppingDistance = 1f;

    private Animator animator;
    private Rigidbody rb;
    private bool isGrounded = true;

    private Queue<IEnumerator> actionQueue = new Queue<IEnumerator>();
    private bool isPerformingAction = false;

    private Vector3 targetPosition;
    private bool hasTarget = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isPerformingAction && actionQueue.Count > 0)
        {
            StartCoroutine(PerformAction(actionQueue.Dequeue()));
        }

        if (hasTarget)
        {
            MoveTowardsTarget();
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
    }

    private IEnumerator PerformAction(IEnumerator action)
    {
        isPerformingAction = true;
        yield return StartCoroutine(action);
        isPerformingAction = false;
    }

    #region Movement
    public void MoveToPosition(Vector3 destination)
    {
        targetPosition = destination;
        hasTarget = true;
    }

    public void EnqueueMove(Vector3 destination)
    {
        actionQueue.Enqueue(MoveActionCoroutine(destination));
    }

    private IEnumerator MoveActionCoroutine(Vector3 destination)
    {
        MoveToPosition(destination);
        while (hasTarget)
        {
            yield return null;
        }
    }

    private void MoveTowardsTarget()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;
        float distance = direction.magnitude;

        if (distance > stoppingDistance)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

            Vector3 move = direction.normalized * moveSpeed * Time.deltaTime;
            rb.MovePosition(transform.position + move);

            animator.SetBool("IsWalking", true);
        }
        else
        {
            animator.SetBool("IsWalking", false);
            hasTarget = false;
        }
    }
    #endregion

    #region Jump
    public void Jump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger("Jump");
            isGrounded = false;
        }
    }

    public void EnqueueJump()
    {
        actionQueue.Enqueue(JumpCoroutine());
    }

    private IEnumerator JumpCoroutine()
    {
        Jump();
        yield return null;
    }
    #endregion

    #region Talk
    public void EnqueueTalk(string dialogue, float duration = 2f)
    {
        actionQueue.Enqueue(TalkCoroutine(dialogue, duration));
    }

    private IEnumerator TalkCoroutine(string dialogue, float duration)
    {
        animator.SetBool("IsTalking", true);
        Debug.Log($"{gameObject.name} says: {dialogue}");

        DialogueManager dialogueManager = Object.FindFirstObjectByType<DialogueManager>();
        if (dialogueManager != null)
            dialogueManager.ShowDialogue(gameObject.name, dialogue, duration);

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        animator.SetBool("IsTalking", false);
    }
    #endregion

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
