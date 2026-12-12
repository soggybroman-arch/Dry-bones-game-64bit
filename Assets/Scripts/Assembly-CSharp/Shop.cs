using TMPro;
using UnityEngine;

public class Shop : MonoBehaviour
{
	public GameObject[] stock;

	public int whichItem;

	public GameObject pointer;

	public TextMeshProUGUI item;

	public TextMeshProUGUI desc;

	public TextMeshProUGUI pricetag;

	public int price;

	public PScript pscript;

	public GameObject cantafford;

	public GameObject onitsway;

	public Sprite nothing;

	private int timer;

	private int wallet;

	public TextMeshProUGUI yourtotal;

	public SnapchatAlternate snpcht;

	public GameObject CoinCommunicator;

	public GameObject GiftCommunicator;

	private void Start()
	{
		GiftCommunicator = GameObject.FindWithTag("Gift Communicator");
		CoinCommunicator = GameObject.FindWithTag("Coin Communicator");
		wallet = 0;
		if (PlayerPrefs.GetInt("mode") == 1)
		{
			wallet = 9000;
		}
		Select(whichItem);
	}

	public static Shop Current;

	private void OnEnable()
	{
		Current = this;
	}

	private void OnDisable()
	{
		if (Current == this)
		{
			Current = null;
		}
	}

	public int SelectedPrice
	{
		get { return price; }
	}

	public bool SelectedSoldOut
	{
		get
		{
			Stock s = SelectedStock();
			return s == null || !s.available || s.desc == "Sold out";
		}
	}

	private Stock SelectedStock()
	{
		if (stock == null || whichItem < 0 || whichItem >= stock.Length || stock[whichItem] == null)
		{
			return null;
		}
		return stock[whichItem].GetComponent<Stock>();
	}

	private void Select(int index)
	{
		if (stock == null || stock.Length == 0)
		{
			return;
		}
		whichItem = Mathf.Clamp(index, 0, stock.Length - 1);
		Stock s = SelectedStock();
		if (s == null)
		{
			return;
		}
		pointer.transform.position = stock[whichItem].transform.position;
		item.text = s.itemName;
		desc.text = s.desc;
		price = s.price;
		pricetag.text = price.ToString();
		cantafford.SetActive(value: false);
		onitsway.SetActive(value: false);
	}

	private void Update()
	{
		if (FrameGate.Skip)
		{
			return;
		}
		if (CoinBank.Active)
		{
			wallet = CoinBank.Coins;
		}
		else if (PlayerPrefs.GetInt("mode") != 1 && CoinCommunicator != null)
		{
			int parsed;
			if (int.TryParse(CoinCommunicator.name.Replace("new", ""), out parsed))
			{
				wallet = parsed;
			}
		}
		yourtotal.text = wallet.ToString();
		if (Input.GetKeyDown(KeyCode.S))
		{
			Select((whichItem < stock.Length - 1) ? (whichItem + 1) : 0);
		}
		if (Input.GetKeyDown(KeyCode.W))
		{
			Select((whichItem != 0) ? (whichItem - 1) : (stock.Length - 1));
		}
		// Touch / mouse: tap an item's row to select it. Buying is done with the Buy button
		// (PhoneExtras draws it on phones) or Space on a keyboard.
		if (FrameGate.MouseDown(0) && !PhoneExtras.OverShopBar(Input.mousePosition))
		{
			int tapped = TappedItem(Input.mousePosition);
			if (tapped >= 0 && tapped != whichItem)
			{
				Select(tapped);
			}
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			TryBuy();
		}
		if (timer > 0)
		{
			timer--;
		}
		if (timer < 1)
		{
			cantafford.SetActive(value: false);
			onitsway.SetActive(value: false);
		}
	}

	public void TryBuy()
	{
		try
		{
			Stock s = SelectedStock();
			if (s == null)
			{
				return;
			}
			if (CoinBank.Active)
			{
				wallet = CoinBank.Coins;
			}
			if (!cantafford.activeSelf)
			{
				if (s.available && wallet >= price)
				{
					if (s.desc != "Sold out")
					{
						Buy();
					}
				}
				else if (s.desc != "Sold out")
				{
					CantAfford();
				}
			}
			if ((cantafford.activeSelf && timer < 76) || (onitsway.activeSelf && timer < 76))
			{
				timer = 5;
			}
		}
		catch (System.Exception e)
		{
			Debug.LogException(e);
		}
	}

	private void Buy()
	{
		Stock s = SelectedStock();
		if (CoinBank.Active)
		{
			CoinBank.Coins = wallet - price;
		}
		else if (CoinCommunicator != null)
		{
			CoinCommunicator.name = "new" + (wallet - price);
		}
		s.available = false;
		s.image = nothing;
		s.desc = "Sold out";
		desc.text = s.desc;
		if (GiftCommunicator == null)
		{
			GiftCommunicator = GameObject.FindWithTag("Gift Communicator");
		}
		timer = 80;
		onitsway.SetActive(value: true);
		if (PlayerPrefs.GetInt("mode") == 1)
		{
			wallet -= price;
		}
		if (s.giftGiven != null)
		{
			s.giftGiven.SetActive(value: true);
		}
		string gift = null;
		if (whichItem == 0)
		{
			gift = "Mushroom";
		}
		if (whichItem == 1)
		{
			gift = "Cherry";
		}
		if (whichItem == 2)
		{
			gift = "EyeLiner";
		}
		if (gift != null && GiftCommunicator != null)
		{
			GiftCommunicator.name = gift;
		}
		else if (snpcht != null && snpcht.isActiveAndEnabled)
		{
			snpcht.StartCoroutine(snpcht.SendGift());
		}
	}

	// Picks the item whose row the tap landed in (nearest item by height on screen).
	private int TappedItem(Vector2 screenPos)
	{
		if (stock == null || stock.Length == 0)
		{
			return -1;
		}
		Canvas canvas = GetComponentInParent<Canvas>();
		Camera cam = null;
		if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
		{
			cam = (canvas.worldCamera != null) ? canvas.worldCamera : Camera.main;
		}
		int best = -1;
		float bestDist = float.MaxValue;
		float spacing = float.MaxValue;
		float prevY = 0f;
		bool hasPrev = false;
		for (int i = 0; i < stock.Length; i++)
		{
			if (stock[i] == null || !stock[i].activeInHierarchy)
			{
				continue;
			}
			Vector2 p = RectTransformUtility.WorldToScreenPoint(cam, stock[i].transform.position);
			if (hasPrev)
			{
				spacing = Mathf.Min(spacing, Mathf.Abs(p.y - prevY));
			}
			prevY = p.y;
			hasPrev = true;
			float d = Mathf.Abs(p.y - screenPos.y);
			if (d < bestDist)
			{
				bestDist = d;
				best = i;
			}
		}
		if (spacing == float.MaxValue || spacing < 1f)
		{
			spacing = Screen.height * 0.1f;
		}
		return (bestDist <= spacing * 0.5f) ? best : -1;
	}

	private void CantAfford()
	{
		MonoBehaviour.print("cant afford");
		timer = 80;
		cantafford.SetActive(value: true);
	}
}
