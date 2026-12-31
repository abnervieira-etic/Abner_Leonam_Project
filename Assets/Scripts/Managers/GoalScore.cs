using System.Collections;
using Unity.Cinemachine;
using UnityEngine;



public class GoalScore : MonoBehaviour
{
    [SerializeField] private GameObject goalVFX;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {
            
            if (gameObject.CompareTag ("leftGoal"))
            {
                ScoreManager.SMinstance.AddScore2();
                BallSpawner.Ballinstance.SpawnSystem();
                PlayerBehaviour.P1instance.ResetPos();
                PlayerBehaviour.P2instance.ResetPos();
                StartCoroutine(P1WinnerZoom());
                UImanager.instance.CallGoal(); 
                UImanager.instance.HideModifier();              
                ReturnModifier();
            }
            else if (gameObject.CompareTag ("rightGoal"))
            {
                ScoreManager.SMinstance.AddScore1();
                BallSpawner.Ballinstance.SpawnSystem();
                PlayerBehaviour.P1instance.ResetPos();
                PlayerBehaviour.P2instance.ResetPos();
                StartCoroutine(P2WinnerZoom()); 
                UImanager.instance.CallGoal(); 
                UImanager.instance.HideModifier();
                ReturnModifier();  
            }
        } 
    }
    void ReturnModifier()
    {
        if (ModifierManager.instance.activeModifier != null)
        {
            OBJpooler.Instance.ReturnObject(ModifierManager.instance.activeModifier);
        }
    }

    IEnumerator P1WinnerZoom()
    {
        CinemachineTargetGroup targetGroup = FindObjectOfType<CinemachineTargetGroup>();
        targetGroup.Targets[0].Weight = 0f; 
        targetGroup.Targets[1].Weight = 1f;
        goalVFX.SetActive(true);
        yield return new WaitForSeconds(2f);        
        goalVFX.SetActive(false);
        targetGroup.Targets[0].Weight = 1f; 
        targetGroup.Targets[1].Weight = 1f; 
    }

    IEnumerator P2WinnerZoom()
    {
        CinemachineTargetGroup targetGroup = FindObjectOfType<CinemachineTargetGroup>();
        targetGroup.Targets[0].Weight = 1f; 
        targetGroup.Targets[1].Weight = 0f; 
        goalVFX.SetActive(true);
        yield return new WaitForSeconds(2f);
        goalVFX.SetActive(false);
        targetGroup.Targets[0].Weight = 1f; 
        targetGroup.Targets[1].Weight = 1f; 
    }

}
