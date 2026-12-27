using UnityEngine;

public class LocalCurrencyLoader : MonoBehaviour
{
	public TextMesh text1;

	public TextMesh text2;

	public string localCurrencyString;

	public Purchaser thePurchaser;

	private void Update()
	{
		if (localCurrencyString == "--")
		{
			localCurrencyString = thePurchaser.ReturnCurrency();
			if (localCurrencyString != "--")
			{
				text1.text = localCurrencyString;
				text2.text = text1.text;
			}
		}
	}
}
