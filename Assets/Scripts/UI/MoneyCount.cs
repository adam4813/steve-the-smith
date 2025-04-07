using TMPro;
using UnityEngine;

public class MoneyCount : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;

    public void SetMoney(int amount)
    {
        moneyText.text =amount.ToString();
    }
}
