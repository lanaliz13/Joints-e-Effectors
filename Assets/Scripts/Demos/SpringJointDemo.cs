using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Demonstração 2: SpringJoint2D
    /// Objeto suspenso por uma mola elástica com renderização dinâmica de espiras em zigue-zague.
    /// </summary>
    public class SpringJointDemo : MonoBehaviour
    {
        private Rigidbody2D _anchorRb;
        private Rigidbody2D _weightRb;
        private SpringJoint2D _joint;
        private LineRenderer _springRenderer;

        private Vector3 _anchorPos;
        private Vector3 _initialWeightPos;
        private float _pulseTimer;
        private const int SpringCoils = 14;

        public void Initialize(Vector3 boothCenter)
        {
            _anchorPos = boothCenter + new Vector3(0f, 2.0f, 0f);
            _initialWeightPos = boothCenter + new Vector3(0f, -0.4f, 0f);

            // 1. Suporte superior (Âncora)
            GameObject anchorObj = new GameObject("Spring_Anchor");
            anchorObj.transform.SetParent(transform, false);
            anchorObj.transform.position = _anchorPos;

            _anchorRb = anchorObj.AddComponent<Rigidbody2D>();
            _anchorRb.bodyType = RigidbodyType2D.Static;

            PhysicsLabSpriteFactory.CreateVisualObject("Mount_Visual", anchorObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.3f, 0.45f, 0.6f, 1f),
                Vector3.zero, new Vector3(1.2f, 0.25f, 1f), sortingOrder: 2);

            // 2. Peso suspenso (Weight)
            GameObject weightObj = new GameObject("Spring_Weight");
            weightObj.transform.SetParent(transform, false);
            weightObj.transform.position = _initialWeightPos;

            _weightRb = weightObj.AddComponent<Rigidbody2D>();
            _weightRb.mass = 2.0f;
            _weightRb.linearDamping = 0.02f;
            _weightRb.angularDamping = 0.5f;
            _weightRb.constraints = RigidbodyConstraints2D.FreezeRotation;

            BoxCollider2D weightCol = weightObj.AddComponent<BoxCollider2D>();
            weightCol.size = new Vector2(0.9f, 0.9f);

            PhysicsLabSpriteFactory.CreateVisualObject("Weight_Visual", weightObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.15f, 0.85f, 0.5f, 1f),
                Vector3.zero, new Vector3(0.9f, 0.9f, 1f), sortingOrder: 2);

            // 3. Componente SpringJoint2D nativo
            _joint = weightObj.AddComponent<SpringJoint2D>();
            _joint.connectedBody = _anchorRb;
            _joint.autoConfigureDistance = false;
            _joint.distance = 1.6f;
            _joint.frequency = 2.2f;
            _joint.dampingRatio = 0.06f;

            // 4. Visual da mola com LineRenderer em zigue-zague
            GameObject springObj = new GameObject("Spring_Line");
            springObj.transform.SetParent(transform, false);
            _springRenderer = springObj.AddComponent<LineRenderer>();
            _springRenderer.material = PhysicsLabSpriteFactory.SharedMaterial;
            _springRenderer.startColor = new Color(0.2f, 1.0f, 0.7f, 0.95f);
            _springRenderer.endColor = new Color(0.1f, 0.8f, 0.9f, 0.95f);
            _springRenderer.startWidth = 0.08f;
            _springRenderer.endWidth = 0.08f;
            _springRenderer.positionCount = SpringCoils + 2;
            _springRenderer.useWorldSpace = true;
            _springRenderer.sortingOrder = 1;

            // 5. Bounds Resetter
            BoothBoundsResetter resetter = weightObj.AddComponent<BoothBoundsResetter>();
            Bounds bounds = new Bounds(boothCenter, new Vector3(6.5f, 6.0f, 10f));
            resetter.Setup(bounds, _weightRb);
        }

        private void Update()
        {
            if (_springRenderer == null || _weightRb == null) return;

            Vector3 start = _anchorPos;
            Vector3 end = _weightRb.transform.position + new Vector3(0f, 0.45f, 0f);
            Vector3 dir = end - start;
            Vector3 normal = new Vector3(-dir.y, dir.x, 0f).normalized;

            _springRenderer.SetPosition(0, start);
            for (int i = 1; i <= SpringCoils; i++)
            {
                float t = (float)i / (SpringCoils + 1);
                float side = (i % 2 == 0) ? 1f : -1f;
                Vector3 pointOnLine = Vector3.Lerp(start, end, t);
                Vector3 coilOffset = normal * (side * 0.22f);
                _springRenderer.SetPosition(i, pointOnLine + coilOffset);
            }
            _springRenderer.SetPosition(SpringCoils + 1, end);
        }

        private void FixedUpdate()
        {
            if (_weightRb == null) return;

            // Pulso periódico suave a cada 3.5 segundos para garantir oscilação perpétua
            _pulseTimer += Time.fixedDeltaTime;
            if (_pulseTimer >= 3.5f)
            {
                _pulseTimer = 0f;
                if (Mathf.Abs(_weightRb.linearVelocity.y) < 1.0f)
                {
                    _weightRb.AddForce(new Vector2(0f, 6.5f), ForceMode2D.Impulse);
                }
            }
        }

        public void ResetDemo()
        {
            _pulseTimer = 0f;
            if (_weightRb != null)
            {
                _weightRb.linearVelocity = Vector2.zero;
                _weightRb.angularVelocity = 0f;
                _weightRb.transform.position = _initialWeightPos;
            }
        }
    }
}
