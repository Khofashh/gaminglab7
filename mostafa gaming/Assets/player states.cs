using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerstates : MonoBehaviour

{
    public int health = 3;
    public int lives = 3;

    private float flickerTime = 0f;
    public float flickerDuration = 0.1f;

    private SpriteRenderer sr;

    public bool isImmune = false;
    private float immunityTime = 0f;
   public float immunityDuration = 1f;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();  
    }
    void SpriteFlicker()
{
    if (flickerTime < flickerDuration)
    {
        flickerTime = flickerTime + Time.deltaTime;
    }
    else if (flickerTime >= flickerDuration)
    {
        sr.enabled = !sr.enabled;
        flickerTime = 0;
    }
}
    public void TakeDamage(int damage)
{
    if (isImmune == false)
    {
        health = health - damage;

        if (health < 0)
        {
            health = 0;
        } 
                // Update health text
        GameObject.Find("PlayerHealthText").GetComponent<Text>().text =
            "Health: " + health.ToString();

        if (health <= 0 && lives > 0)
        {
            lives--;
            Debug.Log("Player Health: " + health.ToString());
            Debug.Log("Player Lives: " + lives.ToString());
        }

        isImmune = true;
        immunityTime = 0f;
    }
}


    // Update is called once per frame
    void Update()
    {
         if (isImmune == true)
    {
        SpriteFlicker();
        immunityTime = immunityTime + Time.deltaTime;

        if (immunityTime >= immunityDuration)
        {
            isImmune = false;
            sr.enabled = true;
        }
    }
    }
}
