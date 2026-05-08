using System.Collections;
using UnityEngine;

public class SpawnTrap : MonoBehaviour
{
    [Header("Trap")]
    [SerializeField] private GameObject positivTrap;
    [SerializeField] private GameObject negativTrap;

    [Header("Core")]
    [SerializeField] private int countTraps = 0;
    [SerializeField] private int distance = 6;
    private void Start() => Spawn();
    void Spawn()
    {
        for (int i = 1; i < countTraps + 1; i++)
        {
            int rand = Random.Range(0, 2);
            if(rand == 0)
            {
                GameObject positiv = Instantiate(positivTrap, transform.position, Quaternion.identity);
                GameObject negativ = Instantiate(negativTrap, transform.position, Quaternion.identity);
                positiv.transform.position = new Vector3(1.4f, 0.77f, distance * i);
                negativ.transform.position = new Vector3(-1.4f, 0.77f, distance * i);
                positiv.transform.parent = transform;
                negativ.transform.parent = transform;
                positiv.GetComponent<SetValue>().oppositeTrap = negativ;
                negativ.GetComponent<SetValue>().oppositeTrap = positiv;
                continue;
            }
            else if(rand == 1)
            {
                GameObject positiv = Instantiate(positivTrap, transform.position, Quaternion.identity);
                GameObject negativ = Instantiate(negativTrap, transform.position, Quaternion.identity);
                positiv.transform.position = new Vector3(-1.4f, 0.77f, distance * i);
                negativ.transform.position = new Vector3(1.4f, 0.77f, distance * i);
                positiv.transform.parent = transform;
                negativ.transform.parent = transform;
                positiv.GetComponent<SetValue>().oppositeTrap = negativ;
                negativ.GetComponent<SetValue>().oppositeTrap = positiv;
                continue;
            }
        }
    }
}
