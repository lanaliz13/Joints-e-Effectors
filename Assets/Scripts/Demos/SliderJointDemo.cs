using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Demonstração 3: SliderJoint2D
    /// Plataforma deslizante guiada horizontalmente com limites físicos e motor bidirecional.
    /// </summary>
    public class SliderJointDemo : MonoBehaviour
    {
        private Rigidbody2D _anchorRb;
        private Rigidbody2D _platformRb;
        private Rigidbody2D _cargoRb;
        private SliderJoint2D _joint;

        private Vector3 _boothCenter;
        private Vector3 _initialPlatformPos;
        private Vector3 _initialCargoPos;

        private const float LimitDistance = 1.8f;
        private const float MotorVelocity = 2.2f;

        public void Initialize(Vector3 boothCenter)
        {
            _boothCenter = boothCenter;
            _initialPlatformPos = boothCenter + new Vector3(0f, 0.2f, 0f);
            _initialCargoPos = boothCenter + new Vector3(0f, 0.8f, 0f);

            // 1. Trilho / Suporte Estático (Âncora)
            GameObject anchorObj = new GameObject("Slider_Anchor");
            anchorObj.transform.SetParent(transform, false);
            anchorObj.transform.position = boothCenter;

            _anchorRb = anchorObj.AddComponent<Rigidbody2D>();
            _anchorRb.bodyType = RigidbodyType2D.Static;

            // Visual do trilho guia
            PhysicsLabSpriteFactory.CreateVisualObject("Rail_Visual", anchorObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.25f, 0.35f, 0.5f, 1f),
                new Vector3(0f, 0.2f, 0f), new Vector3(4.2f, 0.12f, 1f), sortingOrder: 1);

            // Batente esquerdo
            PhysicsLabSpriteFactory.CreateVisualObject("Stopper_Left", anchorObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.9f, 0.3f, 0.3f, 1f),
                new Vector3(-LimitDistance - 0.2f, 0.2f, 0f), new Vector3(0.18f, 0.6f, 1f), sortingOrder: 2);

            // Batente direito
            PhysicsLabSpriteFactory.CreateVisualObject("Stopper_Right", anchorObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.9f, 0.3f, 0.3f, 1f),
                new Vector3(LimitDistance + 0.2f, 0.2f, 0f), new Vector3(0.18f, 0.6f, 1f), sortingOrder: 2);

            // 2. Plataforma Móvel (Carriage)
            GameObject platformObj = new GameObject("Slider_Platform");
            platformObj.transform.SetParent(transform, false);
            platformObj.transform.position = _initialPlatformPos;

            _platformRb = platformObj.AddComponent<Rigidbody2D>();
            _platformRb.mass = 3.0f;
            _platformRb.gravityScale = 0f; // Guiada no trilho horizontal

            BoxCollider2D platCol = platformObj.AddComponent<BoxCollider2D>();
            platCol.size = new Vector2(1.5f, 0.38f);

            PhysicsLabSpriteFactory.CreateVisualObject("Platform_Visual", platformObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.1f, 0.75f, 0.85f, 1f),
                Vector3.zero, new Vector3(1.5f, 0.38f, 1f), sortingOrder: 3);

            // 3. Componente SliderJoint2D nativo
            _joint = platformObj.AddComponent<SliderJoint2D>();
            _joint.connectedBody = _anchorRb;
            _joint.autoConfigureConnectedAnchor = false;
            _joint.anchor = Vector2.zero;
            _joint.connectedAnchor = new Vector2(0f, 0.2f);
            _joint.angle = 0f; // Eixo estritamente horizontal
            _joint.useLimits = true;
            _joint.limits = new JointTranslationLimits2D
            {
                min = -LimitDistance,
                max = LimitDistance
            };

            _joint.useMotor = true;
            _joint.motor = new JointMotor2D
            {
                motorSpeed = MotorVelocity,
                maxMotorTorque = 1000f
            };

            // 4. Objeto de Carga apoiado sobre a plataforma (passageiro)
            GameObject cargoObj = new GameObject("Slider_Cargo");
            cargoObj.transform.SetParent(transform, false);
            cargoObj.transform.position = _initialCargoPos;

            _cargoRb = cargoObj.AddComponent<Rigidbody2D>();
            _cargoRb.mass = 0.8f;
            _cargoRb.gravityScale = 1.0f;

            BoxCollider2D cargoCol = cargoObj.AddComponent<BoxCollider2D>();
            cargoCol.size = new Vector2(0.5f, 0.5f);

            PhysicsLabSpriteFactory.CreateVisualObject("Cargo_Visual", cargoObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(1.0f, 0.85f, 0.2f, 1f),
                Vector3.zero, new Vector3(0.5f, 0.5f, 1f), sortingOrder: 4);

            // 5. Bounds Resetter
            BoothBoundsResetter platformReset = platformObj.AddComponent<BoothBoundsResetter>();
            platformReset.Setup(new Bounds(boothCenter, new Vector3(6.5f, 6.0f, 10f)), _platformRb);

            BoothBoundsResetter cargoReset = cargoObj.AddComponent<BoothBoundsResetter>();
            cargoReset.Setup(new Bounds(boothCenter, new Vector3(6.5f, 6.0f, 10f)), _cargoRb);
        }

        private void FixedUpdate()
        {
            if (_joint == null || _platformRb == null) return;

            // Inversão automática ao atingir extremidades
            float translation = _joint.jointTranslation;
            JointMotor2D motor = _joint.motor;

            if (translation >= LimitDistance - 0.08f)
            {
                motor.motorSpeed = -MotorVelocity;
                _joint.motor = motor;
            }
            else if (translation <= -LimitDistance + 0.08f)
            {
                motor.motorSpeed = MotorVelocity;
                _joint.motor = motor;
            }
        }

        public void ResetDemo()
        {
            if (_platformRb != null)
            {
                _platformRb.linearVelocity = Vector2.zero;
                _platformRb.angularVelocity = 0f;
                _platformRb.transform.position = _initialPlatformPos;
            }
            if (_cargoRb != null)
            {
                _cargoRb.linearVelocity = Vector2.zero;
                _cargoRb.angularVelocity = 0f;
                _cargoRb.transform.position = _initialCargoPos;
                _cargoRb.transform.rotation = Quaternion.identity;
            }
            if (_joint != null)
            {
                JointMotor2D motor = _joint.motor;
                motor.motorSpeed = MotorVelocity;
                _joint.motor = motor;
            }
        }
    }
}
