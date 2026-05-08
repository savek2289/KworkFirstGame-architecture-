using UnityEngine;

public class StatePlayer : MonoBehaviour
{
    public static int YearsNow;

    [SerializeField] private int m_yearsNow = 1990;

    private void Start() => YearsNow = m_yearsNow;
}
