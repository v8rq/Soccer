using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Player : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textScore;
    [SerializeField] private TextMeshProUGUI textGoal;
    private StarterAssetsInputs starterAssetsInputs;
    private Animator animator;
    private Ball ballAttachedToPlayer;
    private float timeShot = -1f;
    private AudioSource soundDribble;
    private AudioSource soundCheer;
    private AudioSource soundKick;

    private int myScore, otherScore;
    private float goalTextColorAlpha;
    private CharacterController controller;
    private float distanceSinceLastDribble;

    // إبقاء الأنميشن على طبقة الركل المنفصلة (Layer 1)
    public const int ANIMATION_LAYER_SHOOT = 1;

    public Ball BallAttachedToPlayer { get => ballAttachedToPlayer; set => ballAttachedToPlayer = value; }

    void Start()
    {
        starterAssetsInputs = GetComponent<StarterAssetsInputs>();
        animator = GetComponent<Animator>();
        soundDribble = GameObject.Find("Sound/dribble").GetComponent<AudioSource>();
        soundCheer = GameObject.Find("Sound/cheer").GetComponent<AudioSource>();
        soundKick = GameObject.Find("Sound/kick").GetComponent<AudioSource>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float speed = new Vector3(controller.velocity.x, 0, controller.velocity.z).magnitude;
        if (starterAssetsInputs.Shoot)
        {
            starterAssetsInputs.Shoot = false;
            timeShot = Time.time;

            // رفع وزن طبقة الركل فوراً لتغطي على الجري
            animator.SetLayerWeight(ANIMATION_LAYER_SHOOT, 1f);
            // تشغيل الأنميشن قسراً في الطبقة الفرعية
            animator.Play("Shoot", ANIMATION_LAYER_SHOOT, 1f);
        }

        if (timeShot > 0)
        {
            // منطق ركل الكرة المحدث بناءً على صورتك الأخيرة
            if (ballAttachedToPlayer != null && Time.time - timeShot > 0.2f)
            {
                soundKick.Play();
                ballAttachedToPlayer.StickToPlayer = false;

                Rigidbody rigidbody = ballAttachedToPlayer.GetComponent<Rigidbody>();
                if (rigidbody != null)
                {
                    // حساب اتجاه الركلة مع رفعة خفيفة للأعلى
                    Vector3 shootdirection = transform.forward;
                    shootdirection.y += 0.2f;

                    // إطلاق الكرة بقوة Impulse
                    rigidbody.AddForce(shootdirection * 20f, ForceMode.Impulse);
                }

                ballAttachedToPlayer = null; // تصفير المتغير
            }

            // إنهاء وقت الركلة
            if (Time.time - timeShot > 0.5f)
            {
                timeShot = -1f;
            }
        }
        else
        {
            // إخفاء تأثير طبقة الركل تدريجياً ليعود أنميشن الجري الطبيعي
            if (animator != null)
            {
                float currentWeight = animator.GetLayerWeight(ANIMATION_LAYER_SHOOT);
                animator.SetLayerWeight(ANIMATION_LAYER_SHOOT, Mathf.Lerp(currentWeight, 0f, Time.deltaTime * 10f));
            }
        }
        if (goalTextColorAlpha > 0)
        {
            // تقليل الشفافية تدريجياً بمرور الوقت
            goalTextColorAlpha -= Time.deltaTime;

            // تطبيق الشفافية الجديدة على نص الهدف
            textGoal.alpha = goalTextColorAlpha;

            // عمل تأثير تكبير حجم الخط تدريجياً أثناء الاختفاء
            textGoal.fontSize = 200f - (goalTextColorAlpha * 10f);
        }
        if (ballAttachedToPlayer != null)
        {
            // زيادة المسافة المقطوعة بناءً على سرعة اللاعب الحالية والوقت
            distanceSinceLastDribble += speed * Time.deltaTime;

            // إذا قطع اللاعب مسافة أكبر من 1 متر (أو وحدة قياس)
            if (distanceSinceLastDribble > 3f)
            {
                // تشغيل صوت تنطيط الكرة وتصفير العداد لإعادة الحساب
                soundDribble.Play();
                distanceSinceLastDribble = 0f;
            }
        }
    }
    public void IncreaseMyScore()
    {
        myScore++;
        UpdateScore();
    }

    public void IncreaseOtherScore()
    {
        otherScore++;
        UpdateScore();
    }

    private void UpdateScore()
    {
        textScore.text = "Score: " + myScore.ToString() + "-" + otherScore.ToString();
        goalTextColorAlpha = 1f;
        soundCheer.Play();
    }
}