using TMPro;
using UnityEngine;

/// <summary>
/// Only updates the on-screen texts. It contains no game rules.
/// </summary>
public class SlotUIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private TMP_Text messageText;

    public void SetBalance(int amount) { balanceText.text = "BALANCE: " + amount; }
    public void SetBet(int amount)     { betText.text = "BET: " + amount; }
    public void SetWin(int amount)     { winText.text = "WIN: " + amount; }
    public void SetMessage(string msg) { messageText.text = msg; }
}