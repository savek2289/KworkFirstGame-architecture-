using UnityEngine;

public class CollisionInitTrap : MonoBehaviour
{
    private SetValue setValue;

    private void Start() => setValue = GetComponentInParent<SetValue>();

    private void OnTriggerEnter(Collider other)
    {
        var takeYears = other.GetComponent<ITakeYears>();
        if (takeYears == null)
            return;
        int i = setValue.Points;
        takeYears?.GetYear(i);
        Destroy(setValue.oppositeTrap);
        Destroy(setValue.gameObject);
    }
}
