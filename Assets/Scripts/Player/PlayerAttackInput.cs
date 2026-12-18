using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackInput : MonoBehaviour
{
    private CharacterAnimations playerAnimation;
    public GameObject attackPoint;

    void Awake()
    {
        playerAnimation = GetComponent<CharacterAnimations>();
    }

    void Update()
    {
        // defend when K pressed
        if (Input.GetKeyDown(KeyCode.K))
        {
            playerAnimation.Defend(true);
        }

        // release Defence when J Is released
        if (Input.GetKeyUp(KeyCode.K))
        {
            playerAnimation.UnFreezeAnimation();
            playerAnimation.Defend(false);
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            int randomAttack = Random.Range(0, 4);

            switch (randomAttack)
            {
                case 0:
                    playerAnimation.Attack_0();
                    break;

                case 1:
                    playerAnimation.Attack_1();
                    break;

                case 2:
                    playerAnimation.Attack_2();
                    break;

                case 3:
                    playerAnimation.Attack_3();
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
