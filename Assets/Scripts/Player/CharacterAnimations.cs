using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimations : MonoBehaviour
{
    private Animator anim;

    void Awake () {
        anim = GetComponent<Animator>();
    }

    public void Walk(bool walk) {
        anim.SetBool("IsWalk", walk);
    }

    public void Defend(bool defence) {
        anim.SetBool("IsDefence", defence);
    }

    public void Attack_0() {
        anim.SetTrigger("Attack0");
    }

    public void Attack_1() {
        anim.SetTrigger("Attack1");
    }

    public void Attack_2() {
        anim.SetTrigger("Attack2");
    }

    public void Attack_3() {
        anim.SetTrigger("Attack3");
    }

    public void FreezeAnimation() {
        anim.speed = 0f;
    }

    public void UnFreezeAnimation() {
        anim.speed = 1f;
    }
}
