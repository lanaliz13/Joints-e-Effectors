using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Demonstração 1: HingeJoint2D
    /// Pêndulo oscilante preso a um ponto fixo com cabo visível e oscilação contínua.
    /// </summary>
    public class HingeJointDemo : MonoBehaviour
    {
        private Rigidbody2D _anchorRb;
        private Rigidbody2D _bobRb;
        private HingeJoint2D _joint;
        private LineRenderer _cableRenderer;

        private Vector3 _anchorPos;
        private Vector3 _initialBobPos;

        public void Initialize(Vector3 boothCenter)
        {
            _anchorPos = boothCenter + new Vector3(0f, 1.8f, 0f);
            _initialBobPos = boothCenter + new Vector3(1.8f, 0.4f, 0f);

            // 1. Ponto de fixação (Âncora estática)
            GameObject anchorObj = new GameObject("Hinge_Anchor");
            anchorObj.transform.SetParent(transform, false);
            anchorObj.transform.position = _anchorPos;

            _anchorRb = anchorObj.AddComponent<Rigidbody2D>();
            _anchorRb.bodyType = RigidbodyType2D.Static;

            CircleCollider2D anchorCol = anchorObj.AddComponent<CircleCollider2D>();
            anchorCol.radius = 0.2f;

            PhysicsLabSpriteFactory.CreateVisualObject("Anchor_Visual", anchorObj.transform,
                PhysicsLabSpriteFactory.CircleSprite, new Color(0.95f, 0.75f, 0.2f, 1f),
                Vector3.zero, new Vector3(0.5f, 0.5f, 1f), sortingOrder: 2);

            // 2. Objeto oscilante (Pêndulo / Bob)
            GameObject bobObj = new GameObject("Hinge_Bob");
            bobObj.transform.SetParent(transform, false);
            bobObj.transform.position = _initialBobPos;

            _bobRb = bobObj.AddComponent<Rigidbody2D>();
            _bobRb.mass = 2.0f;
            _bobRb.linearDamping = 0.05f;
            _bobRb.angularDamping = 0.05f;

            CircleCollider2D bobCol = bobObj.AddComponent<CircleCollider2D>();
            bobCol.radius = 0.4f;

            PhysicsLabSpriteFactory.CreateVisualObject("Bob_Visual", bobObj.transform,
                PhysicsLabSpriteFactory.CircleSprite, new Color(1.0f, 0.35f, 0.25f, 1f),
                Vector3.zero, new Vector3(0.85f, 0.85f, 1f), sortingOrder: 2);

            // 3. Componente HingeJoint2D nativo
            _joint = bobObj.AddComponent<HingeJoint2D>();
            _joint.connectedBody = _anchorRb;
            _joint.autoConfigureConnectedAnchor = false;
            _joint.anchor = (Vector2)(_anchorPos - _initialBobPos);
            _joint.connectedAnchor = Vector2.zero;
            _joint.enableCollision = false;

            // Habilita motor suave para manter o pêndulo oscilando perpetuamente
            _joint.useMotor = true;
            JointMotor2D motor = new JointMotor2D
            {
                motorSpeed = 50f,
                maxMotorTorque = 40f
            };
            _joint.motor = motor;

            // 4. Cabo visual com LineRenderer
            GameObject cableObj = new GameObject("Hinge_Cable");
            cableObj.transform.SetParent(transform, false);
            _cableRenderer = cableObj.AddComponent<LineRenderer>();
            _cableRenderer.material = PhysicsLabSpriteFactory.SharedMaterial;
            _cableRenderer.startColor = new Color(0.8f, 0.85f, 0.95f, 0.9f);
            _cableRenderer.endColor = new Color(0.95f, 0.75f, 0.25f, 0.9f);
            _cableRenderer.startWidth = 0.06f;
            _cableRenderer.endWidth = 0.06f;
            _cableRenderer.positionCount = 2;
            _cableRenderer.useWorldSpace = true;
            _cableRenderer.sortingOrder = 1;

            // 5. Bounds Resetter
            BoothBoundsResetter resetter = bobObj.AddComponent<BoothBoundsResetter>();
            Bounds bounds = new Bounds(boothCenter, new Vector3(6.5f, 6.0f, 10f));
            resetter.Setup(bounds, _bobRb);
        }

        private void Update()
        {
            if (_cableRenderer != null && _bobRb != null)
            {
                _cableRenderer.SetPosition(0, _anchorPos);
                _cableRenderer.SetPosition(1, _bobRb.transform.position);
            }
        }

        private void FixedUpdate()
        {
            if (_joint == null || _bobRb == null) return;

            // Alterna o sentido do motor baseado no ângulo atual para oscilação harmônica perpétua
            float currentAngle = _joint.jointAngle;
            JointMotor2D motor = _joint.motor;

            if (currentAngle > 45f)
            {
                motor.motorSpeed = -45f;
                _joint.motor = motor;
            }
            else if (currentAngle < -45f)
            {
                motor.motorSpeed = 45f;
                _joint.motor = motor;
            }
        }

        public void ResetDemo()
        {
            if (_bobRb != null)
            {
                _bobRb.linearVelocity = Vector2.zero;
                _bobRb.angularVelocity = 0f;
                _bobRb.transform.position = _initialBobPos;
                _bobRb.transform.rotation = Quaternion.identity;
            }
            if (_joint != null)
            {
                JointMotor2D motor = _joint.motor;
                motor.motorSpeed = 50f;
                _joint.motor = motor;
            }
        }
    }
}
