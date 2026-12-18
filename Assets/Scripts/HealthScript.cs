using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;

public class HealthScript : MonoBehaviour
{
    public float health = 100f;
    private float maxHealth = 100f;

    private float xDeath = -90f;
    private float deathSmooth = 0.9f;
    private float rotateTime = 0.23f;
    private bool playerDied;

    public bool isPlayer;
    [SerializeField]
    private Image healthUI;
    [HideInInspector]
    public bool shieldActivated;

    private CharacterSoundFX soundFX;

    void Awake()
    {
        soundFX = GetComponentInChildren<CharacterSoundFX>();
        maxHealth = health;
    }

    void Update()
    {
        if (playerDied)
        {
            RotateAfterDeath();
        }
    }

    public void ApplyDamage(float damage)
    {
        if (shieldActivated)
        {
            return;
        }

        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        if (healthUI != null)
        {
            healthUI.fillAmount = health / maxHealth;
        }

        if (health <= 0)
        {
            soundFX.Die();

            // Đảm bảo chỉ xử lý chết một lần
            health = 0;

            if (isPlayer)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                GameManager.Instance.Victory();
            }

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

    public void SetMaxHealth(float newHealth)
    {
        maxHealth = newHealth;
        health = maxHealth;
    }
}
