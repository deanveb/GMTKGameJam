using System.Collections;
using UnityEditor.Build.Content;
using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    [SerializeField] GameObject Player;
    [SerializeField] float xAxis, yAxis;
    private float tpTime;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            StartCoroutine(teleport());
        }
    }
    IEnumerator teleport()
    {
        yield return new WaitForSeconds(tpTime);
        Player.transform.position = new Vector2(xAxis, yAxis);
    }
}