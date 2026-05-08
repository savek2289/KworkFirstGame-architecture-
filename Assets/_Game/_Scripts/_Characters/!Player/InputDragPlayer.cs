using System;
using System.Collections;
using UnityEngine;

public class InputDragPlayer : MonoBehaviour
{   
    public event Action<bool, float> OnDragStatus;

    [SerializeField] private float m_speed = 5;

    private void OnMouseDrag() => OnDragStatus?.Invoke(true, m_speed);
    private void OnMouseUp() => OnDragStatus?.Invoke(false, m_speed);

}
