using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Add this using directive
public class ScoreUI : MonoBehaviour
{
    Global globalObj;
    TMPro.TextMeshProUGUI scoreText; // Use TextMeshProUGUI

    void Start()
    {
        GameObject g = GameObject.Find("GlobalObject");
        globalObj = g.GetComponent<Global>();
        scoreText = gameObject.GetComponent<TMPro.TextMeshProUGUI>();
    }

    void Update()
    {
        scoreText.text = globalObj.score.ToString();
    }
}
