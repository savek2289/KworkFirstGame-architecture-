using TMPro;
using UnityEngine;

public class SetValue : MonoBehaviour
{
    [HideInInspector]
    public int Points => points;

    [HideInInspector]
    public GameObject oppositeTrap;

    [SerializeField] private bool m_isPositive = true;

    [SerializeField] private TMP_Text m_textValue;

    private int points;
    
    private void Start()
    {
        if (m_isPositive)
            RandomPoints(1, 11);
        else
            RandomPoints(-11, 0);
    }
    private void RandomPoints(int minValue, int maxValue)
    {
        if (minValue > maxValue)
            Debug.LogError("NotCorrentValue");

        points = Random.Range(minValue, maxValue);
        m_textValue.text = $"{points.ToString()}  years";
    }
    public int ReturnYears(int s)
    {
        s = s+s;
        return points; 
    }
}
