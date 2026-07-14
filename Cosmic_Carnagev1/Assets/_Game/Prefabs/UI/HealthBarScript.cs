using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Slider slider;
    [SerializeField] private ShipStats shipStats;
    [SerializeField] private Transform ship;
    [SerializeField] private Vector3 offsetPosition;

    private void Awake()
    {
        // Component references
        slider = gameObject.GetComponent<Slider>();
        shipStats = gameObject.GetComponentInParent<ShipStats>();

        ship = shipStats.transform;
        offsetPosition = transform.localPosition;
    }

    private void Start()
    {
        // Set initial HP to max
        slider.maxValue = shipStats.maxHP;
    }

    private void LateUpdate()
    {
        if (ship == null) return;

        // Make sure healthbar doesn't rotate and move and stays in place
        transform.SetPositionAndRotation(ship.position + offsetPosition, Quaternion.identity);
    }

    public void SetHealth(float health)
    {
        slider.value = health;
        
        Transform canvas = transform.GetChild(0);
        canvas.gameObject.SetActive(health < slider.maxValue);
    }
}
