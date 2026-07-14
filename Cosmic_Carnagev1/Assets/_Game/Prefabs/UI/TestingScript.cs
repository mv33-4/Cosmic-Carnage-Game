using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestingScript : MonoBehaviour
{
    [SerializeField] private ShipStats shipStats;
    // Start is called before the first frame update
    void Start()
    {
        shipStats = gameObject.GetComponent<ShipStats>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            shipStats.TakeDamage(50);
        }
    }
}
