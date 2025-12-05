using TMPro;
using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    public TMP_Text doorText;
    
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, 20f);

        if (hits.Length > 0)
        {
            RaycastHit closest = hits[0];
            foreach (RaycastHit rayhit in hits)
            {
                if (rayhit.distance < closest.distance)
                {
                    closest = rayhit;
                }
            }
            Debug.Log("En yakın obje : "+closest.collider.name + "Obje Mesafesi : " + closest.distance.ToString("F2"));
            doorText.text = "En yakın obje : " + closest.collider.name + "Obje Mesafesi : " + closest.distance.ToString("F2");
        }

        Debug.DrawRay(ray.origin,ray.direction * 20f,Color.red);


    }
}
