using UnityEngine;

namespace ErbilRacing.Vehicle
{
    public enum MobileControlStyle
    {
        TouchButtons,   // دوگمەی چەپ و ڕاست لەسەر شاشە
        SteeringWheel,  // سوکانی سەر شاشە
        GyroscopeTilt   // لارکردنەوەی مۆبایل
    }

    [RequireComponent(typeof(Rigidbody))]
    public class MobileCarController : MonoBehaviour
    {
        [Header("Car Specs - تایبەتمەندی ئۆتۆمبێل")]
        public string carName = "Toyota Land Cruiser 2024";
        public float motorForce = 1800f;
        public float brakeForce = 3500f;
        public float maxSteerAngle = 32f;
        public float maxSpeedKMH = 260f;

        [Header("Nitro System - سیستەمی نایترۆ")]
        public float nitroAmount = 100f;
        public float nitroBoostMultiplier = 1.45f;
        public bool isUsingNitro = false;

        [Header("Wheel Colliders")]
        public WheelCollider frontLeftWheel;
        public WheelCollider frontRightWheel;
        public WheelCollider rearLeftWheel;
        public WheelCollider rearRightWheel;

        [Header("Mobile Input")]
        public MobileControlStyle controlStyle = MobileControlStyle.TouchButtons;
        private float steerInput;
        private float throttleInput;
        private bool isBraking;
        private Rigidbody rb;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            rb.centerOfMass = new Vector3(0, -0.6f, 0); // بۆ ڕاگرتنی هاوسەنگی لە پێچەکاندا
        }

        private void Update()
        {
            ReadMobileInputs();
            HandleNitro();
        }

        private void FixedUpdate()
        {
            ApplyMotor();
            ApplySteering();
        }

        private void ReadMobileInputs()
        {
            if (controlStyle == MobileControlStyle.GyroscopeTilt)
            {
                steerInput = Mathf.Clamp(Input.acceleration.x * 2.2f, -1f, 1f);
            }
            // بۆ TouchButtons و SteeringWheel لە ڕێگەی UI EventTrigger نرخەکان دەنێردرێن
        }

        // UI Button Hooks
        public void SetThrottle(float value) => throttleInput = value;
        public void SetSteer(float value) => steerInput = value;
        public void SetBrake(bool braking) => isBraking = braking;
        public void SetNitro(bool active) => isUsingNitro = active && nitroAmount > 5f;

        private void ApplyMotor()
        {
            float currentSpeedKMH = rb.linearVelocity.magnitude * 3.6f;
            float activeForce = (currentSpeedKMH < maxSpeedKMH) ? throttleInput * motorForce : 0f;

            if (isUsingNitro && nitroAmount > 0f)
            {
                activeForce *= nitroBoostMultiplier;
            }

            rearLeftWheel.motorTorque = activeForce;
            rearRightWheel.motorTorque = activeForce;

            float currentBrake = isBraking ? brakeForce : 0f;
            frontLeftWheel.brakeTorque = currentBrake;
            frontRightWheel.brakeTorque = currentBrake;
            rearLeftWheel.brakeTorque = currentBrake;
            rearRightWheel.brakeTorque = currentBrake;
        }

        private void ApplySteering()
        {
            float steerAngle = steerInput * maxSteerAngle;
            frontLeftWheel.steerAngle = steerAngle;
            frontRightWheel.steerAngle = steerAngle;
        }

        private void HandleNitro()
        {
            if (isUsingNitro && nitroAmount > 0f)
            {
                nitroAmount -= 25f * Time.deltaTime;
                if (nitroAmount <= 0f)
                {
                    nitroAmount = 0f;
                    isUsingNitro = false;
                }
            }
            else
            {
                nitroAmount = Mathf.Min(100f, nitroAmount + 6f * Time.deltaTime);
            }
        }
    }
}
