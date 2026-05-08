using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private InputDragPlayer m_inputDrag;

    [Header("Movement")]
    [SerializeField] private Transform m_target;
    [SerializeField] private float m_speed = 5f;
    [SerializeField] private float m_right = 2.7f;

    private Camera cameraMain;

    private bool dragPlayer = false;
    void Start() => cameraMain = Camera.main;

    private void FixedUpdate()
    {
        if(dragPlayer)
        {
            Vector3 posPlayer = transform.position;
            Vector3 posCam = cameraMain.transform.position;

            transform.position = Vector3.MoveTowards(posPlayer, m_target.position, m_speed * Time.deltaTime);
            cameraMain.transform.position = new Vector3(posCam.x, posCam.y, posPlayer.z - 2.1F);

            Ray ray = cameraMain.ScreenPointToRay(Input.mousePosition);

            transform.position = new Vector3(ray.direction.x * m_right,
                transform.position.y, transform.position.z);
        }
    }
    private void OnEnable()
    {
        m_inputDrag.OnDragStatus += ChangeStatusDrag;
    }

    private void OnDisable()
    {
        m_inputDrag.OnDragStatus -= ChangeStatusDrag;
    }

    void ChangeStatusDrag(bool init, float speed)
    {
        if(dragPlayer == init)
            return;

        dragPlayer = init;
        m_speed = speed;
    }
}
