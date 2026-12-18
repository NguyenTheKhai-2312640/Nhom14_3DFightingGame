using UnityEngine;

public class DifficultyLoader : MonoBehaviour
{
    [SerializeField] private HealthScript enemyHealth;
    [SerializeField] private EnemyController enemyController;

    private void Start()
    {
        int difficulty = PlayerPrefs.GetInt("Difficulty", 0);

        float hp = 100f;
        float attack = 10f;

        switch (difficulty)
        {
            case 0: // Normal
                hp = 100f;
                attack = 10f;
                break;

            case 1: // Hard
                hp = 500f;
                attack = 20f;
                break;

            case 2: // Extra
                hp = 1000f;
                attack = 50f;
                break;
        }

        enemyHealth.SetMaxHealth(hp);
        enemyController.SetAttackDamage(attack);

        Debug.Log("Difficulty: " + difficulty +
                  " | Enemy HP: " + hp +
                  " | Attack: " + attack);
    }
}
