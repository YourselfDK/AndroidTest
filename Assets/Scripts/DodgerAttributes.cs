using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class DodgerAttributes
{
    int curHealth;
    int curMaxHealth;
    public int curScore;

    public DodgerAttributes(int score, int health, int maxHealth)
    {
        this.curHealth = health;
        this.curMaxHealth = maxHealth;
        this.curScore = score;
    }

    public void changeHealth(int effectOnHealth)
    {
        curHealth += effectOnHealth;
        Mathf.Clamp(curHealth, 0, curMaxHealth);
    }

    public void changeScore(int effecOnScore)
    {
        curScore += effecOnScore;
    }

    public int getHealth()
    {
        return curHealth;
    }

    public int getMaxHealth()
    {
        return curMaxHealth;
    }

    public int getScore()
    {
        return curScore;
    }
}
