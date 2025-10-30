// Arman_Moldash_122_Unity

using UnityEngine;

public class MyScript : MonoBehaviour
{
    public float speed;
    public GameObject[] objects;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        Vector3 movementVector = new Vector3(moveHorizontal, 0, moveVertical);

        foreach (GameObject obj in objects)
        {

            if (obj != null)
            {
                obj.transform.position += movementVector * speed * Time.deltaTime;

                Vector3 pos = obj.transform.position;

                if (pos.x > 5f) pos.x = 5f;
                if (pos.x < -5f) pos.x = -5f;
                if (pos.z > 5f) pos.z = 5f;
                if (pos.z < -5f) pos.z = -5f;

                obj.transform.position = pos;
            }
        }


        Debug.Log(moveHorizontal);
        
    }
}

