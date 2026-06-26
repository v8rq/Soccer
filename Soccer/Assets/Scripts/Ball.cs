using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private Transform transformPlayer;
    private bool stickToPlayer;
    private Transform playerBallPosition;
    float speed;
    Vector2 previousLocation; // تم تعديلها إلى Vector2 لتجنب أي تعارض في حساب المسافات
    Player scriptPlayer;

    public bool StickToPlayer { get => stickToPlayer; set => stickToPlayer = value; }

    void Start()
    {
        // هذا السطر تم تعديله ليتطابق تماماً مع ترتيب الكائنات في الـ Hierarchy عندك
        playerBallPosition = transformPlayer.Find("Geometry").Find("Player1 1").Find("BallLocation");
        scriptPlayer = transformPlayer.GetComponent<Player>();
    }

    void Update()
    {
        if (!StickToPlayer)
        {
            float distanceToPlayer = Vector3.Distance(transformPlayer.position, transform.position);
            if (distanceToPlayer < 0.5f)
            {
                stickToPlayer = true;
                if (scriptPlayer != null)
                {
                    scriptPlayer.BallAttachedToPlayer = this;
                }
            }
        }
        else
        {
            if (transformPlayer == null || playerBallPosition == null) return;

            Vector2 currentLocation = new Vector2(transform.position.x, transform.position.z);
            speed = Vector2.Distance(currentLocation, previousLocation) / Time.deltaTime;
            transform.position = playerBallPosition.position;
            transform.Rotate(new Vector3(transformPlayer.right.x, 0, transformPlayer.right.z), speed, Space.World);
            previousLocation = currentLocation;
        }
        // جملة الـ if كاملة لإعادة توليد الكرة عشوائياً
        if (transform.position.y < -2)
        {
            transform.position = new Vector3(Random.value * 36.63f - 7.46f, 0f, Random.value * 82.41f - 46.67f);
            Rigidbody rigidbody = GetComponent<Rigidbody>();
            rigidbody.velocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
        }
    }

}