using UnityEngine;

namespace PhysicsLab2D
{
    /// <summary>
    /// Demonstração 5: AreaEffector2D
    /// Região de vento vertical que aplica força contínua ascendente sobre objetos dinâmicos.
    /// </summary>
    public class AreaEffectorDemo : MonoBehaviour
    {
        private Rigidbody2D _ball1Rb;
        private Rigidbody2D _ball2Rb;
        private Vector3 _spawnPos1;
        private Vector3 _spawnPos2;

        public void Initialize(Vector3 boothCenter)
        {
            _spawnPos1 = boothCenter + new Vector3(-0.6f, -1.0f, 0f);
            _spawnPos2 = boothCenter + new Vector3(0.6f, 0.5f, 0f);

            // 1. Paredes do túnel de vento (guia de circulação contínua)
            CreateWall("Wall_Left", boothCenter + new Vector3(-2.2f, 0f, 0f), new Vector3(0.2f, 3.8f, 1f));
            CreateWall("Wall_Right", boothCenter + new Vector3(2.2f, 0f, 0f), new Vector3(0.2f, 3.8f, 1f));
            CreateWall("Floor", boothCenter + new Vector3(0f, -1.8f, 0f), new Vector3(4.6f, 0.2f, 1f));

            // Defletores superiores angulados para direcionar as esferas em recirculação contínua
            GameObject deflLeft = CreateWall("Deflector_Left", boothCenter + new Vector3(-1.3f, 1.7f, 0f), new Vector3(2.0f, 0.2f, 1f));
            deflLeft.transform.rotation = Quaternion.Euler(0f, 0f, -25f);

            GameObject deflRight = CreateWall("Deflector_Right", boothCenter + new Vector3(1.3f, 1.7f, 0f), new Vector3(2.0f, 0.2f, 1f));
            deflRight.transform.rotation = Quaternion.Euler(0f, 0f, 25f);

            // 2. Zona do AreaEffector2D
            GameObject effectorObj = new GameObject("AreaEffector_Zone");
            effectorObj.transform.SetParent(transform, false);
            effectorObj.transform.position = boothCenter + new Vector3(0f, -0.1f, 0f);

            BoxCollider2D zoneCol = effectorObj.AddComponent<BoxCollider2D>();
            zoneCol.size = new Vector2(3.6f, 3.0f);
            zoneCol.isTrigger = true;
            zoneCol.usedByEffector = true;

            AreaEffector2D areaEffector = effectorObj.AddComponent<AreaEffector2D>();
            areaEffector.useColliderMask = false;
            areaEffector.forceAngle = 90f; // Força vertical para cima
            areaEffector.forceMagnitude = 26f;
            areaEffector.forceVariation = 3f;
            areaEffector.linearDamping = 1.0f;
            areaEffector.angularDamping = 1.0f;

            // Visual da zona de vento (área semitransparente ciano)
            PhysicsLabSpriteFactory.CreateVisualObject("Zone_Visual", effectorObj.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0f, 0.85f, 1f, 0.18f),
                Vector3.zero, new Vector3(3.6f, 3.0f, 1f), sortingOrder: 1);

            // Setas indicativas de direção do vento
            for (int i = -1; i <= 1; i++)
            {
                PhysicsLabSpriteFactory.CreateVisualObject($"WindArrow_{i}", effectorObj.transform,
                    PhysicsLabSpriteFactory.ArrowSprite, new Color(0.2f, 0.95f, 1f, 0.7f),
                    new Vector3(i * 1.1f, -0.6f, 0f), new Vector3(1.1f, 1.1f, 1f), sortingOrder: 2);

                PhysicsLabSpriteFactory.CreateVisualObject($"WindArrow_Top_{i}", effectorObj.transform,
                    PhysicsLabSpriteFactory.ArrowSprite, new Color(0.2f, 0.95f, 1f, 0.7f),
                    new Vector3(i * 1.1f, 0.4f, 0f), new Vector3(1.1f, 1.1f, 1f), sortingOrder: 2);
            }

            // 3. Esferas afetadas pelo vento
            _ball1Rb = CreateWindBall("WindBall_1", _spawnPos1, new Color(1.0f, 0.85f, 0.1f, 1f), 0.7f, boothCenter);
            _ball2Rb = CreateWindBall("WindBall_2", _spawnPos2, new Color(1.0f, 0.25f, 0.65f, 1f), 0.9f, boothCenter);
        }

        private GameObject CreateWall(string name, Vector3 pos, Vector3 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(transform, false);
            wall.transform.position = pos;

            Rigidbody2D rb = wall.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = new Vector2(size.x, size.y);

            PhysicsLabSpriteFactory.CreateVisualObject("Visual", wall.transform,
                PhysicsLabSpriteFactory.SquareSprite, new Color(0.3f, 0.4f, 0.55f, 0.8f),
                Vector3.zero, size, sortingOrder: 2);

            return wall;
        }

        private Rigidbody2D CreateWindBall(string name, Vector3 pos, Color color, float mass, Vector3 boothCenter)
        {
            GameObject ball = new GameObject(name);
            ball.transform.SetParent(transform, false);
            ball.transform.position = pos;

            Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
            rb.mass = mass;
            rb.linearDamping = 0.1f;

            CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            PhysicsLabSpriteFactory.CreateVisualObject("Visual", ball.transform,
                PhysicsLabSpriteFactory.CircleSprite, color,
                Vector3.zero, new Vector3(0.7f, 0.7f, 1f), sortingOrder: 3);

            BoothBoundsResetter resetter = ball.AddComponent<BoothBoundsResetter>();
            resetter.Setup(new Bounds(boothCenter, new Vector3(6.5f, 6.0f, 10f)), rb);

            return rb;
        }

        public void ResetDemo()
        {
            if (_ball1Rb != null)
            {
                _ball1Rb.linearVelocity = Vector2.zero;
                _ball1Rb.angularVelocity = 0f;
                _ball1Rb.transform.position = _spawnPos1;
            }
            if (_ball2Rb != null)
            {
                _ball2Rb.linearVelocity = Vector2.zero;
                _ball2Rb.angularVelocity = 0f;
                _ball2Rb.transform.position = _spawnPos2;
            }
        }
    }
}
