using System.IO;
using UnityEngine;

public class Library : MonoBehaviour
{
	public string path;

	public Texture2D txtr;

	private void Start()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Application.streamingAssetsPath);
		MonoBehaviour.print("Streaming Assets Path: " + Application.streamingAssetsPath);
		directoryInfo.GetFiles("*.*");
		path = Application.streamingAssetsPath;
		FileInfo[] files = new DirectoryInfo(path).GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if (fileInfo.Name.Contains("spritesheet"))
			{
				byte[] data = File.ReadAllBytes(fileInfo.FullName);
				txtr.LoadImage(data);
				Debug.LogError("create sprite");
				Debug.LogError(fileInfo);
				Debug.LogError("got spritesheet");
			}
		}
	}

	private static void ImportExample()
	{
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
	}

	public void LoadFiles()
	{
		path = Application.streamingAssetsPath;
		FileInfo[] files = new DirectoryInfo(path).GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if (fileInfo.Name.Contains("head"))
			{
				byte[] data = File.ReadAllBytes(fileInfo.FullName);
				Debug.LogError("byte array");
				Texture2D texture2D = new Texture2D(900, 900, TextureFormat.DXT1, mipChain: false);
				_ = texture2D.width;
				_ = texture2D.height;
				Debug.LogError("textture2d");
				texture2D.filterMode = FilterMode.Bilinear;
				texture2D.LoadImage(data);
				Sprite.Create(texture2D, new Rect(20f, 294f, 368f, 375f), new Vector2(0.34f, 0.5f), 1f);
				Sprite.Create(texture2D, new Rect(535f, 538f, 269f, 248f), new Vector2(0.5f, 0.5f), 1f);
				Sprite.Create(texture2D, new Rect(0f, 0f, 293f, 279f), new Vector2(0.5f, 0.5f), 1f);
				Sprite.Create(texture2D, new Rect(478f, 0f, 368f, 375f), new Vector2(0.5f, 0.5f), 1f);
				Debug.LogError("create spriteee");
				Debug.LogError(fileInfo);
				Debug.LogError("gotheads");
				Debug.LogError("addingheads");
			}
		}
	}
}
