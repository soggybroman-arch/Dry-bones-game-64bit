using System.Collections.Generic;
using UnityEngine;

public class NewPScript : MonoBehaviour
{
	public List<GameObject> DownRayHolders;

	public List<bool> DownRayHits;

	public List<GameObject> LeftRayHolders;

	public List<bool> LeftRayHits;

	public List<GameObject> RightRayHolders;

	public List<bool> RightRayHits;

	public List<GameObject> UpRayHolders;

	public List<bool> UpRayHits;

	public RaycastHit2D DownRayHit;

	public RaycastHit2D UpRayHit;

	public RaycastHit2D LeftRayHit;

	public RaycastHit2D RightRayHit;

	public LayerMask TerrainMask;

	public float CurrentHorSpeed;

	public float MaxHorWalkSpeed = 2f;

	public float MaxHorRunSpeed = 5f;

	public float WalkHorAcell = 0.2f;

	public float RunHorAcell = 0.3f;

	public float WalkHorBrake = 0.2f;

	public float RunHorBrake = 0.3f;

	public float CurrentVerSpeed;

	public float JumpVerSpeed = 3f;

	public float Gravity = 0.98f;

	public bool Jumping;

	public bool Jumped;

	public bool SprintJumped;

	public bool OnFloor;

	public bool OnCeil;

	public bool OnWallLeft;

	public bool OnWallRight;

	public float JumpBufferTime;

	public float CoyoteTime;

	public float JumpingTime;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		CollisionCheck();
		MonoBehaviour.print(Input.GetAxis("Horizontal"));
		if ((OnFloor && Input.GetButton("Sprint") && Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f) || SprintJumped)
		{
			CurrentHorSpeed += RunHorAcell * Input.GetAxis("Horizontal") * Time.deltaTime;
			CurrentHorSpeed = Mathf.Clamp(CurrentHorSpeed, 0f - MaxHorRunSpeed, MaxHorRunSpeed);
		}
		else if ((OnFloor && Input.GetButton("Sprint") && Mathf.Abs(Input.GetAxisRaw("Horizontal")) <= 0.1f) || SprintJumped)
		{
			MonoBehaviour.print("Runbrake");
			if (Mathf.Abs(CurrentHorSpeed) <= RunHorBrake * Time.deltaTime)
			{
				CurrentHorSpeed = 0f;
			}
			else if (CurrentHorSpeed > 0f)
			{
				CurrentHorSpeed -= RunHorBrake * Time.deltaTime;
			}
			else if (CurrentHorSpeed < 0f)
			{
				CurrentHorSpeed += RunHorBrake * Time.deltaTime;
			}
			CurrentHorSpeed = Mathf.Clamp(CurrentHorSpeed, 0f - MaxHorRunSpeed, MaxHorRunSpeed);
		}
		else if (!Input.GetButton("Sprint") && Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f)
		{
			CurrentHorSpeed += WalkHorAcell * Input.GetAxis("Horizontal") * Time.deltaTime;
			CurrentHorSpeed = Mathf.Clamp(CurrentHorSpeed, 0f - MaxHorWalkSpeed, MaxHorWalkSpeed);
		}
		else if (!Input.GetButton("Sprint") && Mathf.Abs(Input.GetAxisRaw("Horizontal")) <= 0.1f)
		{
			MonoBehaviour.print("Walkbrake");
			if (Mathf.Abs(CurrentHorSpeed) <= WalkHorBrake * Time.deltaTime)
			{
				CurrentHorSpeed = 0f;
			}
			else if (CurrentHorSpeed > 0f)
			{
				CurrentHorSpeed -= WalkHorBrake * Time.deltaTime;
			}
			else if (CurrentHorSpeed < 0f)
			{
				CurrentHorSpeed += WalkHorBrake * Time.deltaTime;
			}
			CurrentHorSpeed = Mathf.Clamp(CurrentHorSpeed, 0f - MaxHorWalkSpeed, MaxHorWalkSpeed);
		}
		if (OnWallLeft)
		{
			CurrentHorSpeed = Mathf.Clamp(CurrentHorSpeed, 0f, MaxHorRunSpeed);
		}
		if (OnWallRight)
		{
			CurrentHorSpeed = Mathf.Clamp(CurrentHorSpeed, 0f - MaxHorRunSpeed, 0f);
		}
		JumpBufferTime -= Time.deltaTime;
		JumpingTime -= Time.deltaTime;
		CoyoteTime -= Time.deltaTime;
		if (OnFloor)
		{
			CurrentVerSpeed = 0f;
			CoyoteTime = 0.2f;
		}
		else
		{
			CurrentVerSpeed += Gravity * Time.deltaTime;
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			JumpBufferTime = 0.2f;
		}
		if ((OnFloor || CoyoteTime > 0f) && JumpBufferTime > 0f)
		{
			Jumping = true;
			JumpingTime = 0.2f;
			CoyoteTime = 0f;
			if (CurrentHorSpeed != Mathf.Clamp(CurrentHorSpeed, 0f - MaxHorWalkSpeed, MaxHorWalkSpeed) && Input.GetButton("Sprint"))
			{
				SprintJumped = true;
			}
		}
		if (Jumping)
		{
			CurrentVerSpeed += JumpVerSpeed * Time.deltaTime;
			if (!Input.GetKey(KeyCode.Space) || OnCeil || JumpingTime < 0f)
			{
				MonoBehaviour.print("JumpStopped");
				Jumping = false;
				Jumped = true;
			}
		}
		if (Jumped && OnFloor)
		{
			Jumped = false;
		}
		base.transform.position = new Vector3(base.transform.position.x + CurrentHorSpeed * Time.deltaTime, base.transform.position.y + CurrentVerSpeed * Time.deltaTime, base.transform.position.z);
	}

	public void CollisionCheck()
	{
		for (int i = 0; i < 3; i++)
		{
			DownRayHit = Physics2D.Raycast(DownRayHolders[i].transform.position, -Vector2.up, 1f, TerrainMask);
			MonoBehaviour.print(DownRayHit.distance);
			MonoBehaviour.print(DownRayHit.collider);
			MonoBehaviour.print((0f - CurrentVerSpeed) * Time.deltaTime + 0.05f);
			DownRayHits[i] = DownRayHit.distance < (0f - CurrentVerSpeed) * Time.deltaTime + 0.05f && (bool)DownRayHit.collider;
		}
		for (int j = 0; j < 3; j++)
		{
			UpRayHit = Physics2D.Raycast(UpRayHolders[j].transform.position, Vector2.up, 1f, TerrainMask);
			UpRayHits[j] = UpRayHit.distance < CurrentVerSpeed * Time.deltaTime - 0.05f && (bool)UpRayHit.collider;
		}
		for (int k = 0; k < 3; k++)
		{
			LeftRayHit = Physics2D.Raycast(LeftRayHolders[k].transform.position, Vector2.left, 1f, TerrainMask);
			LeftRayHits[k] = LeftRayHit.distance < (0f - CurrentHorSpeed) * Time.deltaTime + 0.05f && (bool)LeftRayHit.collider;
			MonoBehaviour.print(LeftRayHit.distance);
			MonoBehaviour.print(LeftRayHit.collider);
			MonoBehaviour.print(CurrentHorSpeed * Time.deltaTime + 0.05f);
		}
		for (int l = 0; l < 3; l++)
		{
			RightRayHit = Physics2D.Raycast(RightRayHolders[l].transform.position, Vector2.right, 1f, TerrainMask);
			RightRayHits[l] = RightRayHit.distance < CurrentHorSpeed * Time.deltaTime - 0.05f && (bool)RightRayHit.collider;
		}
		OnFloor = DownRayHits[0] || DownRayHits[1] || DownRayHits[2];
		OnCeil = UpRayHits[0] || UpRayHits[1] || UpRayHits[2];
		OnWallLeft = LeftRayHits[0] || LeftRayHits[1] || LeftRayHits[2];
		OnWallRight = RightRayHits[0] || RightRayHits[1] || RightRayHits[2];
		SprintJumped = !OnFloor && SprintJumped;
	}
}
