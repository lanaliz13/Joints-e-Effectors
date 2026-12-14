using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Demonstração 4: DistanceJoint2D
    /// Dois objetos dinâmicos conectados mantendo uma distância rigorosamente constante (haste rígida).
    /// </summary>
    public class DistanceJointDemo : MonoBehaviour
    {
        private Rigidbody2D _anchorRb;
        private Rigidbody2D _bodyA;
        private Rigidbody2D _bodyB;
        private DistanceJoint2D _joint;
        private LineRenderer _rodRenderer;
        private LineRenderer _suspensionRenderer;

        private Vector3 _anchorPos;
        private Vector3 _initialPosA;
        private Vector3 _initialPosB;
        private const float FixedDistance = 1.7f;
        private float _impulseTimer;

        public void Initialize(Vector3 boothCenter)
        {
            _anchorPos = boothCenter + new Vector3(0f, 1.9f, 0f);
            _initialPosA = boothCenter + new Vector3(-0.8f, 0.6f, 0f);
            _initialPosB = _initialPosA + new Vector3(FixedDistance, 0f, 0f);

            // 1. Ponto de sustentação superior
            GameObject anchorObj = new GameObject("Distance_Anchor");
            anchorObj.transform.SetParent(transform, false);
            anchorObj.transform.position = _anchorPos;

            _anchorRb = anchorObj.AddComponent<Rigidbody2D>();
            _anchorRb.bodyType = RigidbodyType2D.Static;

            PhysicsLabSpriteFactory.CreateVisualObject("Anchor_Visual", anchorObj.transform,
                PhysicsLabSpriteFactory.CircleSprite, new Color(0.7f, 0.7f, 0.8f, 1f),
                Vector3.zero, new Vector3(0.35f, 0.35f, 1f), sortingOrder: 2);

            // 2. Objeto A (Corpo 1 - dinamico)
            GameObject objA = new GameObject("Distance_BodyA");
            objA.transform.SetParent(transform, false);
            objA.transform.position = _initialPosA;

            _bodyA = objA.AddComponent<Rigidbody2D>();
            _bodyA.mass = 2.0f;
            _bodyA.linearDamping = 0.05f;
            _bodyA.angularDamping = 0.05f;

            CircleCollider2D colA = objA.AddComponent<CircleCollider2D>();
            colA.radius = 0.38f;

            PhysicsLabSpriteFactory.CreateVisualObject("VisualA", objA.transform,
                PhysicsLabSpriteFactory.CircleSprite, new Color(1.0f, 0.55f, 0.1f, 1f),
                Vector3.zero, new Vector3(0.8f, 0.8f, 1f), sortingOrder: 3);

            // Conecta Objeto A à âncora via HingeJoint para permitir movimento oscilante no booth
            HingeJoint2D hingeA = objA.AddComponent<HingeJoint2D>();
            hingeA.connectedBody = _anchorRb;
            hingeA.autoConfigureConnectedAnchor = false;
            hingeA.anchor = Vector2.zero;
            hingeA.connectedAnchor = Vector2.zero;

            // 3. Objeto B (Corpo 2 - dinamico)
            GameObject objB = new GameObject("Distance_BodyB");
            objB.transform.SetParent(transform, false);
            objB.transform.position = _initialPosB;

            _bodyB = objB.AddComponent<Rigidbody2D>();
            _bodyB.mass = 1.5f;
            _bodyB.linearDamping = 0.05f;
            _bodyB.angularDamping = 0.05f;

            CircleCollider2D colB = objB.AddComponent<CircleCollider2D>();
            colB.radius = 0.38f;

            PhysicsLabSpriteFactory.CreateVisualObject("VisualB", objB.transform,
                PhysicsLabSpriteFactory.CircleSprite, new Color(0.75f, 0.25f, 0.95f, 1f),
                Vector3.zero, new Vector3(0.8f, 0.8f, 1f), sortingOrder: 3);

            // 4. Componente DistanceJoint2D nativo conectando Corpo B ao Corpo A
            _joint = objB.AddComponent<DistanceJoint2D>();
            _joint.connectedBody = _bodyA;
            _joint.autoConfigureDistance = false;
            _joint.distance = FixedDistance;
            _joint.maxDistanceOnly = false; // Mantém distância fixa (haste rígida incompressível e inextensível)
            _joint.anchor = Vector2.zero;
            _joint.connectedAnchor = Vector2.zero;
            _joint.enableCollision = false;

            // 5. Linha de suspensão (Âncora -> Objeto A)
            GameObject suspObj = new GameObject("Suspension_Line");
            suspObj.transform.SetParent(transform, false);
            _suspensionRenderer = suspObj.AddComponent<LineRenderer>();
            _suspensionRenderer.material = PhysicsLabSpriteFactory.SharedMaterial;
            _suspensionRenderer.startColor = new Color(0.6f, 0.65f, 0.75f, 0.6f);
            _suspensionRenderer.endColor = new Color(0.6f, 0.65f, 0.75f, 0.6f);
            _suspensionRenderer.startWidth = 0.04f;
            _suspensionRenderer.endWidth = 0.04f;
            _suspensionRenderer.positionCount = 2;
            _suspensionRenderer.useWorldSpace = true;
            _suspensionRenderer.sortingOrder = 1;

            // 6. Linha da haste rígida (Objeto A <-> Objeto B)
            GameObject rodObj = new GameObject("Distance_Rod");
            rodObj.transform.SetParent(transform, false);
            _rodRenderer = rodObj.AddComponent<LineRenderer>();
            _rodRenderer.material = PhysicsLabSpriteFactory.SharedMaterial;
            _rodRenderer.startColor = new Color(1.0f, 0.8f, 0.2f, 0.95f);
            _rodRenderer.endColor = new Color(0.9f, 0.3f, 0.9f, 0.95f);
            _rodRenderer.startWidth = 0.09f;
            _rodRenderer.endWidth = 0.09f;
            _rodRenderer.positionCount = 2;
            _rodRenderer.useWorldSpace = true;
            _rodRenderer.sortingOrder = 2;

            // 7. Bounds Resetter
            Bounds bounds = new Bounds(boothCenter, new Vector3(6.5f, 6.0f, 10f));
            BoothBoundsResetter resetA = objA.AddComponent<BoothBoundsResetter>();
            resetA.Setup(bounds, _bodyA);
            BoothBoundsResetter resetB = objB.AddComponent<BoothBoundsResetter>();
            resetB.Setup(bounds, _bodyB);

            // Impulso inicial tangencial
            _bodyB.AddForce(new Vector2(0f, -4f), ForceMode2D.Impulse);
        }

        private void Update()
        {
            if (_bodyA != null)
            {
                if (_suspensionRenderer != null)
                {
                    _suspensionRenderer.SetPosition(0, _anchorPos);
                    _suspensionRenderer.SetPosition(1, _bodyA.transform.position);
                }
                if (_rodRenderer != null && _bodyB != null)
                {
                    _rodRenderer.SetPosition(0, _bodyA.transform.position);
                    _rodRenderer.SetPosition(1, _bodyB.transform.position);
                }
            }
        }

        private void FixedUpdate()
        {
            if (_bodyA == null || _bodyB == null) return;

            // Impulso periódico suave a cada 4 segundos para manter o sistema duplo em oscilação constante
            _impulseTimer += Time.fixedDeltaTime;
            if (_impulseTimer >= 4.0f)
            {
                _impulseTimer = 0f;
                if (_bodyA.linearVelocity.magnitude < 1.2f)
                {
                    _bodyA.AddForce(new Vector2(3.5f, 1.0f), ForceMode2D.Impulse);
                }
            }
        }

        public void ResetDemo()
        {
            _impulseTimer = 0f;
            if (_bodyA != null)
            {
                _bodyA.linearVelocity = Vector2.zero;
                _bodyA.angularVelocity = 0f;
                _bodyA.transform.position = _initialPosA;
                _bodyA.transform.rotation = Quaternion.identity;
            }
            if (_bodyB != null)
            {
                _bodyB.linearVelocity = Vector2.zero;
                _bodyB.angularVelocity = 0f;
                _bodyB.transform.position = _initialPosB;
                _bodyB.transform.rotation = Quaternion.identity;
                _bodyB.AddForce(new Vector2(0f, -4f), ForceMode2D.Impulse);
            }
        }
    }
}
