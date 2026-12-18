using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackDamage : MonoBehaviour
{
    [Header("Attack Settings")]
    public LayerMask layer;
    public float radius = 1f;
    public float damage = 10f;

    private bool hasDamaged;

    private void OnEnable()
    {
        hasDamaged = false;
    }

    private void Update()
    {
        if (hasDamaged) return;

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            radius,
            layer
        );

        foreach (Collider hit in hits)
        {
            HealthScript targetHealth =
                hit.GetComponentInParent<HealthScript>();

            if (targetHealth == null) continue;

            // Không gây sát thương cho bản thân
            if (targetHealth.gameObject == transform.root.gameObject)
                continue;

            hasDamaged = true;

            targetHealth.ApplyDamage(damage);

            Debug.Log(
                gameObject.name + " gây " + damage +
                " damage cho " + targetHealth.gameObject.name
            );

            gameObject.SetActive(false);
            break;
        }
    }
}