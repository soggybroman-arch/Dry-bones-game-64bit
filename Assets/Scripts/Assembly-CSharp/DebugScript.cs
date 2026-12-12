using TMPro;
using UnityEngine;

public class DebugScript : MonoBehaviour
{
	public GameObject CameraObject;

	public GameObject HandheldObject;

	public GameObject CameraQuad;

	public GameObject HandheldQuad;

	public TextMeshProUGUI DebugText;

	public Material CameraMaterial;

	public Material HandleMaterial;

	public GameObject HintDisplays;

	private void Start()
	{
		DiagnosticActiveItems();
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void DiagnosticActiveItems()
	{
		DebugText.text = CameraObject.activeSelf.ToString() + CameraObject.GetComponent<Camera>().enabled + HandheldObject.activeSelf + HandheldObject.GetComponent<Camera>().enabled + CameraQuad.activeSelf + HandheldQuad.activeSelf;
		HintDisplays.SetActive(value: false);
	}

	public void DiagnoseMaterials()
	{
		DebugText.text = CameraObject.GetComponent<Camera>().targetTexture.name + HandheldObject.GetComponent<Camera>().targetTexture.name;
		HintDisplays.SetActive(value: true);
	}

	public void DiagnoseCanvas()
	{
		DebugText.text = CameraQuad.GetComponent<MeshRenderer>().material.name + HandheldQuad.GetComponent<MeshRenderer>().material.name;
		HintDisplays.SetActive(value: true);
	}
}
