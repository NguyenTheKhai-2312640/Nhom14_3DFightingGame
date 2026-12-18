using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackInput : MonoBehaviour
{
    private CharacterAnimations playerAnimation;
    public GameObject attackPoint;
    private PlayerShield shield;

    private CharacterSoundFX soundFX;

    void Awake()
    {
        playerAnimation = GetComponent<CharacterAnimations>();
        shield = GetComponent<PlayerShield>();

        soundFX = GetComponentInChildren<CharacterSoundFX>();
    }

    void Update()
    {
        // defend when K pressed
        if (Input.GetKeyDown(KeyCode.K) || Input.GetMouseButtonDown(1))
        {
            playerAnimation.Defend(true);

            shield.ActivateShield(true);
        }

        // release Defence when J Is released
        if (Input.GetKeyUp(KeyCode.K) || Input.GetMouseButtonUp(1))
        {
            playerAnimation.UnFreezeAnimation();
            playerAnimation.Defend(false);

            shield.ActivateShield(false);
        }

        if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0))
        {
            int randomAttack = Random.Range(0, 4);

            switch (randomAttack)
            {
                case 0:
                    playerAnimation.Attack_0();
                    soundFX.Attack_0();
                    break;

                case 1:
                    playerAnimation.Attack_1();
                    soundFX.Attack_1();
                    break;

                case 2:
                    playerAnimation.Attack_2();
                    soundFX.Attack_2();
                    break;

                case 3:
                    playerAnimation.Attack_3();
                    soundFX.Attack_3();
                    break;
            }
        }
    }

    void Activate_AttackPoint()
    {
        attackPoint.SetActive(true);
    }
    void Deactivate_AttackPoint()
    {
        if (attackPoint.activeInHierarchy)
        {
            attackPoint.SetActive(false);
        }
    }
}
