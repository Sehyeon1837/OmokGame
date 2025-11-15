using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StoneButton : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    
    public void OnClickButton()
    {
        text.color = Color.white;
    }
}
