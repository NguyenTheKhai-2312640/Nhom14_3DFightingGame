using UnityEngine;
using UnityEngine.UI;

public class DifficultyManager : MonoBehaviour
{
    public enum Difficulty
    {
        Normal,
        Hard,
        Extra
    }

    [Header("Difficulty Buttons")]
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Button extraButton;

    [Header("Check Images")]
    [SerializeField] private GameObject normalCheck;
    [SerializeField] private GameObject hardCheck;
    [SerializeField] private GameObject extraCheck;

    [Header("Enemy References")]
    [HideInInspector] private HealthScript enemyHealth;
    [HideInInspector] private EnemyController enemyController;

    private Difficulty selectedDifficulty = Difficulty.Normal;

    private void Start()
    {
        // Load saved difficulty, default is Normal
        selectedDifficulty = (Difficulty)
            PlayerPrefs.GetInt("Difficulty", 0);

        // Button events
        normalButton.onClick.AddListener(SelectNormal);
        hardButton.onClick.AddListener(SelectHard);
        extraButton.onClick.AddListener(SelectExtra);

        UpdateCheck();
    }

    // Select Normal
    public void SelectNormal()
    {
        selectedDifficulty = Difficulty.Normal;
        UpdateCheck();
        SaveDifficulty();
    }

    // Select Hard
    public void SelectHard()
    {
        selectedDifficulty = Difficulty.Hard;
        UpdateCheck();
        SaveDifficulty();
    }

    // Select Extra
    public void SelectExtra()
    {
        selectedDifficulty = Difficulty.Extra;
        UpdateCheck();
        SaveDifficulty();
    }

    // Only one Check can be active
    private void UpdateCheck()
    {
        normalCheck.SetActive(
            selectedDifficulty == Difficulty.Normal
        );

        hardCheck.SetActive(
            selectedDifficulty == Difficulty.Hard
        );

        extraCheck.SetActive(
            selectedDifficulty == Difficulty.Extra
        );
    }

    // Save selected difficulty
    private void SaveDifficulty()
    {
        PlayerPrefs.SetInt("Difficulty", (int)selectedDifficulty);
        PlayerPrefs.Save();

        Debug.Log("Selected Difficulty: " + selectedDifficulty);
    }

    // Apply difficulty to Enemy
    public void ApplyDifficulty()
    {
        float enemyHP = 100f;
        float enemyAttack = 10f;

        switch (selectedDifficulty)
        {
            case Difficulty.Normal:
                enemyHP = 100f;
                enemyAttack = 10f;
                break;

            case Difficulty.Hard:
                enemyHP = 500f;
                enemyAttack = 20f;
                break;

            case Difficulty.Extra:
                enemyHP = 1000f;
                enemyAttack = 50f;
                break;
        }

        if (enemyHealth != null)
        {
            enemyHealth.SetMaxHealth(enemyHP);
        }

        if (enemyController != null)
        {
            enemyController.attackDamage = enemyAttack;
        }

        Debug.Log(
            "Enemy HP: " + enemyHP +
            " | Attack: " + enemyAttack
        );
    }
}
