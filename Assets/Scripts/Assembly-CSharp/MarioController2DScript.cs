using UnityEngine;

public class MarioController2DScript : MonoBehaviour
{
	public float moveSpeed;

	public float sprintMultiplier;

	public float sprintDelay;

	private float sprintTimer;

	private bool jumpedDuringSprint;

	public float initialJumpForce;

	public float extraJumpForce;

	public float maxExtraJumpTime;

	public float delayToExtraJumpForce;

	private float jumpTimer;

	private bool playerJumped;

	private bool playerJumping;

	public Transform groundChecker;

	private bool isGrounded;

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		isGrounded = Physics2D.Linecast(base.transform.position, groundChecker.position, 1 << LayerMask.NameToLayer("Floor"));
		if (Input.GetButtonDown("Jump") && isGrounded)
		{
			playerJumped = true;
			playerJumping = true;
			jumpTimer = Time.time;
		}
		if (Input.GetButtonUp("Jump") || Time.time - jumpTimer > maxExtraJumpTime)
		{
			playerJumping = false;
		}
		if (Input.GetButtonDown("Horizontal"))
		{
			sprintTimer = Time.time;
			jumpedDuringSprint = false;
		}
	}

	private void FixedUpdate()
	{
		if ((Input.GetButton("Sprint") && Time.time - sprintTimer > sprintDelay && isGrounded) || jumpedDuringSprint)
		{
			GetComponent<Rigidbody2D>().velocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime * sprintMultiplier, GetComponent<Rigidbody2D>().velocity.y);
			if (playerJumped)
			{
				jumpedDuringSprint = true;
			}
		}
		else
		{
			GetComponent<Rigidbody2D>().velocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime, GetComponent<Rigidbody2D>().velocity.y);
		}
		if (playerJumped)
		{
			GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, initialJumpForce));
			playerJumped = false;
		}
		if (playerJumping && Time.time - jumpTimer > delayToExtraJumpForce)
		{
			GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, extraJumpForce));
		}
	}
}
