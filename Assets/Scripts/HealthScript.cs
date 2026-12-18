using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class HealthScript : MonoBehaviour
{
    public float health = 100f;

    private float xDeath = -90f;
    private float deathSmooth = 0.9f;
    private float rotateTime = 0.23f;
    private bool playerDied;

    public bool isPlayer;
    public Image healthUI;

    void Update()
    {
        if (playerDied)
        {
            RotateAfterDeath();
        }
    }

    public void ApplyDamage(float damage)
    {
        health -= damage;

        if (healthUI != null)
        {
            healthUI.fillAmount = health / 100f;
        }

        if (health <= 0)
        {
            GetComponent<Animator>().enabled = false;
            StartCoroutine(AllowRotate());
            if (isPlayer)
            {
                GetComponent<PlayerMovement>().enabled = false;
                GetComponent<PlayerAttackInput>().enabled = false;

                // the player is not the parent game object
                // for the camera anymore
                Camera.main.transform.SetParent(null);

                GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyController>().enabled = false;
            }
            else
            {
                GetComponent<EnemyController>().enabled = false;
                GetComponent<NavMeshAgent>().enabled = false;
            }
        }
    } // apply damage

    void RotateAfterDeath()
    {
        transform.eulerAngles = new Vector3(
        Mathf.Lerp(transform.eulerAngles.x, xDeath, Time.deltaTime * deathSmooth),
        transform.eulerAngles.y, transform.eulerAngles.z);
    }
    IEnumerator AllowRotate()
    {
        playerDied = true;

        yield return new WaitForSeconds(rotateTime);

        playerDied = false;
    }
}
