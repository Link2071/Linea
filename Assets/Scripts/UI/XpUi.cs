using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XpUi : MonoBehaviour
{
    [SerializeField] private Image xpBar;
    [SerializeField] private TMP_Text XpAmountTxt;
    [SerializeField] private TMP_Text XpLevelText;

    void Update()
    {
        xpBar.fillAmount = PlayerXp.instance.lvlCompletionPercent;
        XpAmountTxt.text = $"{PlayerXp.instance.currentXp} / {PlayerXp.instance.maxXp} xp";
        XpLevelText.text = $"Lvl: {PlayerXp.instance.currentLvl}";
    }
}
