using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using System.Collections;

namespace StarterAssets
{
    public class PlayerShoot : MonoBehaviour
    {
        [Header("Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private string shootTriggerName = "Shoot";

        [Header("Input System")]
        [SerializeField] private InputActionReference fireAction;

        [Header("Shooting")]
        [SerializeField] private Transform shootPoint;        // boca da arma
        [SerializeField] private GameObject projectilePrefab; // prefab com Rigidbody + Collider
        [SerializeField] private float projectileSpeed = 40f; // m/s
        [SerializeField] private float spawnForwardOffset = 0.2f; // afasta do player

        [Header("Recoil")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float recoilStrength = 2f;
        [SerializeField] private float recoilRecovery = 5f;

        private int _animIDShoot;
        private float _currentRecoil;

        // cache dos colliders do player (para ignorar)
        private Collider[] _playerColliders;

        private void Awake()
        {
            if (!animator) animator = GetComponent<Animator>();
            _animIDShoot = Animator.StringToHash(shootTriggerName);

            // pega TODOS os colliders do player (inclui CharacterController)
            _playerColliders = GetComponentsInChildren<Collider>(includeInactive: true);
        }

        private void OnEnable()
        {
            if (fireAction != null)
            {
                fireAction.action.performed += OnFire;
                fireAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (fireAction != null)
            {
                fireAction.action.performed -= OnFire;
                fireAction.action.Disable();
            }
        }

        private void Update()
        {
            // suaviza recoil
            if (cameraTransform && _currentRecoil > 0f)
            {
                _currentRecoil = Mathf.MoveTowards(_currentRecoil, 0f, recoilRecovery * Time.deltaTime);
                cameraTransform.localRotation = Quaternion.Euler(-_currentRecoil, 0f, 0f);
            }
        }

        private void OnFire(InputAction.CallbackContext ctx)
        {
            if (animator) animator.SetTrigger(_animIDShoot);

            StartCoroutine(ShootRoutine());
        }



        private IEnumerator ShootRoutine()
        {
            yield return new WaitForSeconds(0.4f);

            FireProjectile();
            ApplyRecoil();
        }


    private void FireProjectile()
        {
            if (!projectilePrefab || !shootPoint) return;

            // posição & rotação: um pequeno offset para frente para não nascer tocando o player
            Vector3 spawnPos = shootPoint.position + shootPoint.forward * spawnForwardOffset;
            Quaternion spawnRot = Quaternion.LookRotation(shootPoint.forward, Vector3.up);

            GameObject go = Instantiate(projectilePrefab, spawnPos, spawnRot);
            go.transform.SetParent(null); // garante que não herda pai

            var rb = go.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // garantia de config física adequada
                rb.isKinematic = false;
                rb.useGravity = false; // ou false se seu tiro for "laser"
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                rb.interpolation = RigidbodyInterpolation.Interpolate;

                // define a velocidade imediatamente (mais robusto que AddForce aqui)
                rb.AddForce(shootPoint.forward * projectileSpeed, ForceMode.VelocityChange);
            }

            // ignora colisão com TODOS os colliders do player
            var projCol = go.GetComponent<Collider>();
            if (projCol != null && _playerColliders != null)
            {
                foreach (var pc in _playerColliders.Where(c => c && c.enabled))
                    Physics.IgnoreCollision(projCol, pc, true);
            }
        }

        private void ApplyRecoil()
        {
            if (!cameraTransform) return;
            _currentRecoil = Mathf.Clamp(_currentRecoil + recoilStrength, 0f, recoilStrength * 2f);
        }
    }
}
