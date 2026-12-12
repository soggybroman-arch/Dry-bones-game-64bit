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
		pointer.transform.position = stock[0].transform.position;
		item.text = "";
		desc.text = "";
		pricetag.text = "";
		wallet = 0;
		if (PlayerPrefs.GetInt("mode") == 1)
		{
			wallet = 9000;
		}
		pointer.transform.position = stock[whichItem].transform.position;
		item.text = stock[whichItem].GetComponent<Stock>().itemName;
		desc.text = stock[whichItem].GetComponent<Stock>().desc;
		price = stock[whichItem].GetComponent<Stock>().price;
		pricetag.text = price.ToString();
		cantafford.SetActive(value: false);
		onitsway.SetActive(value: false);
	}

	private void Update()
	{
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
			if (whichItem < stock.Length - 1)
			{
				whichItem++;
			}
			else
			{
				whichItem = 0;
			}
			pointer.transform.position = stock[whichItem].transform.position;
			item.text = stock[whichItem].GetComponent<Stock>().itemName;
			desc.text = stock[whichItem].GetComponent<Stock>().desc;
			price = stock[whichItem].GetComponent<Stock>().price;
			pricetag.text = price.ToString();
			cantafford.SetActive(value: false);
			onitsway.SetActive(value: false);
		}
		if (Input.GetKeyDown(KeyCode.W))
		{
			if (whichItem != 0)
			{
				whichItem--;
			}
			else
			{
				whichItem = stock.Length - 1;
			}
			pointer.transform.position = stock[whichItem].transform.position;
			item.text = stock[whichItem].GetComponent<Stock>().itemName;
			desc.text = stock[whichItem].GetComponent<Stock>().desc;
			price = stock[whichItem].GetComponent<Stock>().price;
			pricetag.text = price.ToString();
			cantafford.SetActive(value: false);
			onitsway.SetActive(value: false);
		}
		// Touch / mouse: tap an item to select it, tap the selected item again to buy it.
		bool tapBuy = false;
		if (Input.GetMouseButtonDown(0))
		{
			int tapped = TappedItem(Input.mousePosition);
			if (tapped >= 0)
			{
				if (tapped == whichItem && !cantafford.activeSelf && !onitsway.activeSelf)
				{
					tapBuy = true;
				}
				else if (tapped != whichItem)
				{
					whichItem = tapped;
					pointer.transform.position = stock[whichItem].transform.position;
					item.text = stock[whichItem].GetComponent<Stock>().itemName;
					desc.text = stock[whichItem].GetComponent<Stock>().desc;
					price = stock[whichItem].GetComponent<Stock>().price;
					pricetag.text = price.ToString();
					cantafford.SetActive(value: false);
					onitsway.SetActive(value: false);
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.Space) || tapBuy)
		{
			if (!cantafford.activeSelf)
			{
				if (stock[whichItem].GetComponent<Stock>().available && wallet >= price)
				{
					if (stock[whichItem].GetComponent<Stock>().desc != "Sold out")
					{
						Buy();
					}
					MonoBehaviour.print("buy");
				}
				else if (stock[whichItem].GetComponent<Stock>().desc != "Sold out")
				{
					CantAfford();
				}
			}
			if ((cantafford.activeSelf && timer < 76) || (onitsway.activeSelf && timer < 76))
			{
				timer = 5;
			}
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
		void Buy()
		{
			if (CoinBank.Active)
			{
				CoinBank.Coins = wallet - price;
			}
			else if (CoinCommunicator != null)
			{
				CoinCommunicator.name = "new" + (wallet - price);
			}
			stock[whichItem].GetComponent<Stock>().available = false;
			stock[whichItem].GetComponent<Stock>().image = nothing;
			stock[whichItem].GetComponent<Stock>().desc = "Sold out";
			ThankYou();
			stock[whichItem].GetComponent<Stock>().giftGiven.SetActive(value: true);
			if (whichItem == 0)
			{
				GiftCommunicator.name = "Mushroom";
			}
			if (whichItem == 1)
			{
				GiftCommunicator.name = "Cherry";
			}
			if (whichItem == 2)
			{
				GiftCommunicator.name = "EyeLiner";
			}
		}
	}

	private int TappedItem(Vector2 screenPos)
	{
		for (int i = 0; i < stock.Length; i++)
		{
			if (stock[i] == null || !stock[i].activeInHierarchy)
			{
				continue;
			}
			RectTransform rt = stock[i].transform as RectTransform;
			if (rt != null)
			{
				Canvas canvas = stock[i].GetComponentInParent<Canvas>();
				Camera cam = null;
				if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
				{
					cam = (canvas.worldCamera != null) ? canvas.worldCamera : Camera.main;
				}
				if (RectTransformUtility.RectangleContainsScreenPoint(rt, screenPos, cam))
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void CantAfford()
	{
		MonoBehaviour.print("cant afford");
		timer = 80;
		cantafford.SetActive(value: true);
	}

	private void ThankYou()
	{
		timer = 80;
		onitsway.SetActive(value: true);
		if (whichItem > 2)
		{
			snpcht.StartCoroutine(snpcht.SendGift());
		}
		if (PlayerPrefs.GetInt("mode") == 1)
		{
			wallet -= price;
		}
	}
}
