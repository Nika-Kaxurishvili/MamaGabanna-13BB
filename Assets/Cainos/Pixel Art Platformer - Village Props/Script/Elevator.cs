using UnityEngine;

using Cainos.LucidEditor;
using Cainos.Common;

namespace Cainos.PixelArtPlatformer_VillageProps
{
    public class Elevator : MonoBehaviour
    {
        [FoldoutGroup("Params")]
        public Vector2 lengthRange = new Vector2(2, 5);

        [FoldoutGroup("Params")]
        public float waitTime = 1.0f;

        [FoldoutGroup("Params")]
        public float moveSpeed = 3.0f;

        [FoldoutGroup("Params")]
        public State startState = State.Up;

        [FoldoutGroup("Reference")]
        public Rigidbody2D platform;

        [FoldoutGroup("Reference")]
        public SpriteRenderer chainL;

        [FoldoutGroup("Reference")]
        public SpriteRenderer chainR;

        private float length;

        private State curState;

        private bool isWaiting = false;

        private float waitTimer;
        private float curSpeed;
        private float targetLength;

        private SecondOrderDynamics secondOrderDynamics =
            new SecondOrderDynamics(4.0f, 0.3f, -0.3f);

        private void Start()
        {
            platform.bodyType = RigidbodyType2D.Kinematic;
            platform.interpolation = RigidbodyInterpolation2D.Interpolate;

            curState = startState;

            length =
                curState == State.Up
                ? lengthRange.y
                : lengthRange.x;

            targetLength = length;

            secondOrderDynamics.Reset(targetLength);

            UpdatePlatform();
        }

        private void Update()
        {
            if (isWaiting)
            {
                waitTimer += Time.deltaTime;

                if (waitTimer > waitTime)
                {
                    isWaiting = false;
                }

                curSpeed = 0.0f;
            }
            else
            {
                if (curState == State.Up)
                {
                    curSpeed = -moveSpeed;

                    if (targetLength < lengthRange.x)
                    {
                        curState = State.Down;

                        isWaiting = true;

                        waitTimer = 0.0f;
                    }
                }
                else
                {
                    curSpeed = moveSpeed;

                    if (targetLength > lengthRange.y)
                    {
                        curState = State.Up;

                        isWaiting = true;

                        waitTimer = 0.0f;
                    }
                }
            }

            targetLength += curSpeed * Time.deltaTime;
        }

        private void FixedUpdate()
        {
            length =
                secondOrderDynamics.Update(
                    targetLength,
                    Time.fixedDeltaTime
                );

            UpdatePlatform();
        }

        private void UpdatePlatform()
        {
            if (length < 0)
            {
                length = 0;
            }

            Vector2 targetPos =
                new Vector2(
                    platform.position.x,
                    transform.position.y - length
                );

            platform.MovePosition(targetPos);

            chainL.size =
                new Vector2(
                    0.09375f,
                    length - 8 * 0.03125f
                );

            chainR.size =
                new Vector2(
                    0.09375f,
                    length - 8 * 0.03125f
                );
        }

        public enum State
        {
            Up,
            Down
        }
    }
}