using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Monitora corpos rígidos dentro de um estande e reinicia suas posições
    /// caso saiam dos limites definidos do painel.
    /// </summary>
    public class BoothBoundsResetter : MonoBehaviour
    {
        [SerializeField] private Bounds _allowedBounds;
        private Rigidbody2D _rb;
        private Vector3 _initialLocalPosition;
        private Quaternion _initialLocalRotation;

        public void Setup(Bounds bounds, Rigidbody2D rb)
        {
            _allowedBounds = bounds;
            _rb = rb;
            _initialLocalPosition = transform.localPosition;
            _initialLocalRotation = transform.localRotation;
        }

        private void Start()
        {
            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody2D>();
            }
            if (_initialLocalPosition == Vector3.zero)
            {
                _initialLocalPosition = transform.localPosition;
                _initialLocalRotation = transform.localRotation;
            }
        }

        private void FixedUpdate()
        {
            if (_rb == null) return;

            // Se o objeto estiver fora dos limites permitidos, reinicia
            if (!_allowedBounds.Contains(transform.position))
            {
                ResetToSpawn();
            }
        }

        public void ResetToSpawn()
        {
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
                _rb.angularVelocity = 0f;
            }
            transform.localPosition = _initialLocalPosition;
            transform.localRotation = _initialLocalRotation;
        }
    }
}
