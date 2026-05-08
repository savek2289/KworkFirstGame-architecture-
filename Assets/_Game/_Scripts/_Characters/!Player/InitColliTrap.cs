using UnityEngine;

public class InitColliTrap : MonoBehaviour, ITakeYears
{
    public void GetYear(int year)
    {
        var InitUI = GetComponentInParent<YearInitUI>();

        if (InitUI == null)
            return;

        InitUI.TextTakeYears(year);
    }
}
