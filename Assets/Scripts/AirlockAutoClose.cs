using UnityEngine;
using System.Collections;

public class AirlockAutoClose : MonoBehaviour
{
    public Animator doorAnimator;
    public float closeDealy = 2.5f;

    private Coroutine closeCoroutine;
    private bool playerInside = false;

    // 玩家进入检测区域 player entries the door detecting area
    private void OnTriggerEnter(Collider other){
        if (!other.CompareTag("Player")) return; // make sure is player
        playerInside = true;

        // 如果正在倒计时，就取消关门
        if (closeCoroutine != null){
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }

    }

    //玩家离开检测区域 player leaves the door detecting area
    private void OnTriggerExit(Collider other){
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        // 防止重复启动倒计时 avoiding start counting again and again
        if (closeCoroutine != null) return;

        // only when door is Open status, the system will start to count time 3s
        if(doorAnimator.GetCurrentAnimatorStateInfo(0).IsName("Airlock_open")){
            closeCoroutine = StartCoroutine(CloseDoor());
        }

    }

    private IEnumerator CloseDoor(){
        yield return new WaitForSeconds(closeDealy);

        if(!playerInside && doorAnimator.GetCurrentAnimatorStateInfo(0).IsName("Airlock_open")){
            doorAnimator.SetTrigger("Close");
        }
        closeCoroutine = null;
    }
}
