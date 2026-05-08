using TMPro;
using UnityEngine;

public class YearInitUI : MonoBehaviour
{
    [SerializeField] private TMP_Text m_text;
    private void Start() => m_text.text = $"YEAR: {(StatePlayer.YearsNow)}";
    public void TextTakeYears(int years)
    {
        StatePlayer.YearsNow += years;
        m_text.text = $"YEAR: {(StatePlayer.YearsNow)}";
    }
}
