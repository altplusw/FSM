using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PriorityBrain : MonoBehaviour
{
    SpriteRenderer NPC2;
    float health = 10f;
    float wood = 10f;
    float timer = 0f;
    float hungerScore = 0f;
    float woodScore = 0f;
    // Start is called before the first frame update
    void Start()
    {
        NPC2 = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        timer+=Time.deltaTime;
        health -= Time.deltaTime;
        wood -= Time.deltaTime * 0.5f;
        if (timer >= 2)
        {
            hungerScore = (10 - health) * 2f;
            woodScore = (10 - wood) * 1.5f;
            timer = 0f;
            if (hungerScore < 5 && woodScore < 5)
            {
                NPC2.color = Color.green;
            }else if (hungerScore > woodScore)
            {
                NPC2.color = Color.red;
            }
            else
            {
                NPC2.color = new Color(0.6f, 0.3f, 0f);
            }
        }
    }
}
