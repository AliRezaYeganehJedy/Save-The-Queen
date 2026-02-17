using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

public class HealthBarUI : MonoBehaviour
{
    public Image fillImage;
    public void UpdateHealth(int currentHealth,int maxHealth)
    {
        fillImage.fillAmount = (float)currentHealth/maxHealth;
    }
}
