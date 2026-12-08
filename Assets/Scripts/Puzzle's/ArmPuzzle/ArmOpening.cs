using UnityEngine;

public class ArmOpening : MonoBehaviour
{
    [SerializeField] private GameObject keycardPart;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ArmTool"))
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, -40);
            keycardPart.SetActive(true);
            Debug.Log("ArmTool collided with the arm!");
        }
    }
}
