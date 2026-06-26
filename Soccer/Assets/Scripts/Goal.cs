using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private Player scriptPlayer;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        // التحقق من أن الكائن الذي دخل المرمى يحمل تاغ الكرة "Ball"
        if (other.gameObject.tag.Equals("Ball"))
        {
            Debug.Log("goal");
            // التحقق إذا دخلت الكرة في مرمى الخصم لزيادة نتيجتك
            if (name.Equals("GoalDetector (1)"))
            {
                scriptPlayer.IncreaseMyScore();
            }
            // خلاف ذلك، تحسب نقطة للخصم
            if (name.Equals("GoalDetector"))
            {
                scriptPlayer.IncreaseOtherScore();
            }
        }
    }
}