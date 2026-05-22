using UnityEngine;

public class TrafficLight : MonoBehaviour
{
    SpriteRenderer NPC;
    
    public enum State
    {
        RED, YELLOW, GREEN, GREY
    }
    
    public State currentState = State.GREEN;
    float timer = 0f;
    float health = 10f;
    
    void Start()
    {
        NPC = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        switch (currentState)
        {
            case State.GREY:
                NPC.color = Color.grey;
                break;
            case State.RED:
                NPC.color = Color.red;
                health -= Time.deltaTime * 3;
                if (timer >= 2f || health <= 0)
                {
                    currentState = State.GREY;
                    timer = 0f;
                }
                break;

            case State.YELLOW:
                NPC.color = Color.yellow;
                health -= Time.deltaTime;
                
                if (health <= 0)  
                {
                    currentState = State.GREY;
                    timer = 0f;
                }
               else if (timer >= 3f)
                    {
                        currentState = State.RED;
                        timer = 0f;
                    }
                break;

            case State.GREEN:
                NPC.color = Color.green;
                if (timer >= 4f)
                {
                    currentState = State.YELLOW;
                    timer = 0f;
                }
                break;
        }
    }
}