using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Hook : MonoBehaviour, IStateable
{
	[HideInInspector] public static Hook instance;
	public void HandleState()
	{
		switch(GameManager.instance.GetState())
		{
			case GameState.START:
				Toggle(true);
				break;
			case GameState.CASTING:
                animator.SetTrigger("isIdle");
                Toggle(true);
				ToggleLogic(true);

				if(!wasCasting)
                    MoveToCastPosition();

				rb.linearVelocityX = 0;
				wasCasting = true;
				isCasting = true;
				
				break;
			case GameState.FISHING:
                animator.SetTrigger("isIdle");
                isMoving = true;
				isCasting = false;
				castTimeElapsed = 0f;
				rb.linearVelocityY = 0f;
				fishingParticle.Play();
				ToggleLogic(true);
				break;
			case GameState.TYPING:
			case GameState.PAUSED:
			case GameState.SESSION_OVER:
                animator.SetTrigger("isIdle");
                isCasting = false;
				ToggleLogic(false);
				break;
		}
	}
	[Header("Casting")]
	[SerializeField] Vector3 castingResetPosition;
	[SerializeField] float castingTime;
	float castTimeElapsed = 0f;
	[SerializeField] float castingSpeed;

	[Header("Fishing")]
	[SerializeField] Vector2 horizontalRangeClamp;
	[SerializeField] float horizontalMoveSpeed;

	[Header("Visuals")]
	[SerializeField] Vector3 hookLineOriginPosition;
	[SerializeField] Vector3 hookLineConnectPositionOffset;
	[SerializeField] ParticleSystem fishingParticle;

	bool isCasting = false;
	bool wasCasting = false;
	bool isMoving = false;

	Rigidbody2D rb;
	Collider2D collider;
	LineRenderer lineRenderer;
	[SerializeField] SpriteRenderer spriteRenderer;
	Animator animator;


	private void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
		collider = GetComponent<Collider2D>();
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		lineRenderer = GetComponentInChildren<LineRenderer>();
		animator = GetComponentInParent<Animator>();
	}

	private void Start()
	{
		if (instance == null)
			instance = this;

		rb = GetComponent<Rigidbody2D>();
		collider = GetComponent<Collider2D>();
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		lineRenderer = GetComponentInChildren<LineRenderer>();
		rb.linearVelocity = Vector2.zero;


	}

    private void Update()
    {
		lineRenderer.positionCount = 0;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, hookLineOriginPosition);
        lineRenderer.SetPosition(1, transform.position + hookLineConnectPositionOffset);
    }

    private void FixedUpdate()
	{
		Debug.Log($"Is casting {isCasting}...is moving {isMoving}");
		if(isCasting)
		{
			castTimeElapsed += Time.fixedDeltaTime;
			if (castTimeElapsed >= castingTime)
			{
				isCasting = false;
				castTimeElapsed = 0f;
				wasCasting = false;
				GameManager.instance.SetState(GameState.FISHING);
			}
		}

		if(isMoving)
		{
            if (Input.GetKey(KeyCode.F))
			{
				Move(-horizontalMoveSpeed);
			}

			else if(Input.GetKey(KeyCode.J))
			{
				Move(horizontalMoveSpeed);
			}

			if (rb.transform.position.x < horizontalRangeClamp.x)
			{
				rb.transform.position = new Vector2(horizontalRangeClamp.x, rb.transform.position.y);
			}
			else if (rb.transform.position.x > horizontalRangeClamp.y)
				rb.transform.position = new Vector2(horizontalRangeClamp.y, rb.transform.position.y);



			if (isCasting)
				CastMove();
		}
	}

    void Move(float moveSpeed)
    {
		rb.AddForce(new Vector2(moveSpeed, 0f));
	}
	void Toggle(bool isOn)
	{
		spriteRenderer.enabled = isOn;
		isMoving = isOn;
	}

	void ToggleLogic(bool isOn)
	{
        collider.enabled = isOn;
        rb.simulated = isOn;
		isMoving = isOn;
    }

	void MoveToCastPosition()
	{
		transform.position = castingResetPosition;
	}

	void CastMove()
	{
		rb.AddForceY(castingSpeed);
        Debug.Log($"Cast moving....adding force {castingSpeed}...velocity is {rb.linearVelocityY}");
    }

	public void Catch()
	{
		animator.Play("Catch");
	}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponentInParent<Fish>())
        {
            FishManager.instance.SetCatchingFish(collision.gameObject.GetComponentInParent<Fish>());
            GameManager.instance.SetState(GameState.TYPING);
            collision.gameObject.GetComponentInParent<Fish>().SetMove(false);
            
        }
    }
}
