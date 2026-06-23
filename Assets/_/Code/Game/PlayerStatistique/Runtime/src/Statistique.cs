using System;
using UnityEngine;
using Core.Runtime;

namespace PlayerStatistique.Runtime
{
    [CreateAssetMenu(fileName = "Statistique", menuName = "Game/Statistique")]
    public class Statistique : ScriptableObject
    {
        [Header("⚙️ Edition des valeurs par défaut")]
        [InspectorName("Modifier les valeurs par défaut")]
        [Tooltip("Active l'édition des valeurs par défaut. Désactive pour éviter les modifications accidentelles")]
        public bool m_editDefaultValues = false;

        [Header("Hp")]
        [InspectorName("Vie maximale")]
        [Tooltip("Points de vie maximum du joueur")]
        public float m_MaxHp = 10f;

        [InspectorName("Vie maximale (défaut)")]
        [Tooltip("Valeur par défaut — modifiable uniquement si 'Modifier les valeurs par défaut' est activé")]
        [ReadOnly] public float m_defaultMaxHp = 10f;

        [Header("Attaque")]
        [InspectorName("Dégâts d'attaque")]
        [Tooltip("Dégâts infligés par chaque attaque")]
        public float m_attackDamage = 10f;
        [InspectorName("Dégâts d'attaque (défaut)")]
        [ReadOnly] public float m_defaultAttackDamage = 10f;

        [InspectorName("Vitesse d'attaque")]
        [Tooltip("Nombre d'attaques par seconde")]
        public float m_attackSpeed = 10f;
        [InspectorName("Vitesse d'attaque (défaut)")]
        [ReadOnly] public float m_defaultAttackSpeed = 10f;

        [InspectorName("Portée d'attaque")]
        [Tooltip("Distance maximale pour toucher une cible")]
        public float m_attackrange = 10f;
        [InspectorName("Portée d'attaque (défaut)")]
        [ReadOnly] public float m_defaultAttackRange = 10f;

        [Header("Projectile")]
        [InspectorName("Vitesse du projectile")]
        [Tooltip("Vitesse de déplacement du projectile en unités/seconde")]
        public float m_projectileSpeed = 10f;
        [InspectorName("Vitesse du projectile (défaut)")]
        [ReadOnly] public float m_defaultProjectileSpeed = 10f;

        [InspectorName("Durée de vie du projectile")]
        [Tooltip("Temps en secondes avant que le projectile disparaisse")]
        public float m_projectileLifeTime = 5f;
        [InspectorName("Durée de vie du projectile (défaut)")]
        [ReadOnly] public float m_defaultProjectileLifeTime = 5f;

        [Header("Mouvement")]
        [Range(1f, 100f)]
        [InspectorName("Vitesse de marche max")]
        [Tooltip("Vitesse maximale du joueur en marchant")]
        public float m_maxWalkSpeed = 10f;
        [InspectorName("Vitesse de marche max (défaut)")]
        [ReadOnly] public float m_defaultMaxWalkSpeed = 10f;

        [Range(0.25f, 50)]
        [InspectorName("Accélération au sol")]
        [Tooltip("Rapidité à atteindre la vitesse cible quand on est au sol. Plus c'est élevé, plus c'est réactif")]
        public float m_groundAcceleration = 10f;
        [InspectorName("Accélération au sol (défaut)")]
        [ReadOnly] public float m_defaultGroundAcceleration = 10f;

        [Range(0.25f, 50)]
        [InspectorName("Décélération au sol")]
        [Tooltip("Rapidité à freiner jusqu'à l'arrêt quand on est au sol")]
        public float m_groundDeceleration = 10f;
        [InspectorName("Décélération au sol (défaut)")]
        [ReadOnly] public float m_defaultGroundDeceleration = 10f;

        [Range(0.25f, 50)]
        [InspectorName("Accélération en l'air")]
        [Tooltip("Rapidité à atteindre la vitesse cible en l'air. Généralement plus faible qu'au sol")]
        public float m_airAcceleration = 10f;
        [InspectorName("Accélération en l'air (défaut)")]
        [ReadOnly] public float m_defaultAirAcceleration = 10f;

        [Range(0.25f, 50)]
        [InspectorName("Décélération en l'air")]
        [Tooltip("Rapidité à freiner en l'air. Généralement plus faible qu'au sol")]
        public float m_airDeceleration = 10f;
        [InspectorName("Décélération en l'air (défaut)")]
        [ReadOnly] public float m_defaultAirDeceleration = 10f;

        [Header("Course")]
        [Range(1f, 100f)]
        [InspectorName("Vitesse de course max")]
        [Tooltip("Vitesse maximale du joueur en courant (touche Run maintenue)")]
        public float m_maxRunSpeed = 10f;
        [InspectorName("Vitesse de course max (défaut)")]
        [ReadOnly] public float m_defaultMaxRunSpeed = 10f;

        [Header("Détection sol / collisions")]
        [InspectorName("Layer du sol")]
        [Tooltip("Le layer Unity utilisé pour détecter le sol et les murs au-dessus")]
        public LayerMask m_groundLayer;

        [InspectorName("Longueur détection sol")]
        [Tooltip("Longueur du raycast vers le bas pour détecter si le joueur est au sol")]
        public float m_groundDetectionRayLenght = 0.02f;

        [InspectorName("Longueur détection plafond")]
        [Tooltip("Longueur du raycast vers le haut pour détecter un choc avec un plafond")]
        public float m_headDetectionRayLenght = 0.02f;

        [Range(0f, 1f)]
        [InspectorName("Largeur hitbox tête (%)")]
        [Tooltip("Largeur de la zone de détection plafond, en proportion de la largeur du collider (0 = rien, 1 = pleine largeur)")]
        public float m_headWidth = 0.75f;

        [Header("Saut")]
        [InspectorName("Hauteur du saut")]
        [Tooltip("Hauteur maximale du saut en unités Unity")]
        public float m_JumpHeight = 10f;
        [InspectorName("Hauteur du saut (défaut)")]
        [ReadOnly] public float m_defaultJumpHeight = 10f;

        [Range(1f, 1.1f)]
        [InspectorName("Facteur de compensation")]
        [Tooltip("Petit multiplicateur pour compenser les imprécisions du calcul de gravité. Laisser proche de 1.054")]
        public float m_jumpHeightCompensationFactor = 1.054f;
        [InspectorName("Facteur de compensation (défaut)")]
        [ReadOnly] public float m_defaultJumpHeightCompensationFactor = 1.054f;

        [InspectorName("Temps jusqu'à l'apex")]
        [Tooltip("Durée en secondes pour atteindre le sommet du saut. Plus c'est petit, plus le saut est rapide")]
        public float m_timeTillJumpApex = 0.35f;
        [InspectorName("Temps jusqu'à l'apex (défaut)")]
        [ReadOnly] public float m_defaultTimeTillJumpApex = 0.35f;

        [Range(0.01f, 5f)]
        [InspectorName("Multiplicateur gravité (relâché)")]
        [Tooltip("Multiplie la gravité quand le joueur relâche le bouton saut en montant. Crée un saut court si on appuie brièvement")]
        public float m_gravityOnReleaseMultiplier = 2f;
        [InspectorName("Multiplicateur gravité (défaut)")]
        [ReadOnly] public float m_defaultGravityOnReleaseMultiplier = 2f;

        [InspectorName("Vitesse de chute max")]
        [Tooltip("Vitesse maximale en tombant vers le bas. Évite que le joueur tombe trop vite")]
        public float m_maxFallSpeed = 26f;
        [InspectorName("Vitesse de chute max (défaut)")]
        [ReadOnly] public float m_defaultMaxFallSpeed = 26f;

        [Range(1, 5)]
        [InspectorName("Nombre de sauts autorisés")]
        [Tooltip("1 = saut simple, 2 = double saut, etc.")]
        public int m_numberOfJumpsAllowed = 2;
        [InspectorName("Nombre de sauts autorisés (défaut)")]
        [ReadOnly] public int m_defaultNumberOfJumpsAllowed = 2;

        [Header("Annulation du saut")]
        [Range(0.02f, 0.3f)]
        [InspectorName("Délai annulation vers le haut")]
        [Tooltip("Temps de transition avant la chute rapide quand on relâche après l'apex. Valeur faible = transition plus nette")]
        public float m_timeForUpwardsCancel = 0.027f;
        [InspectorName("Délai annulation (défaut)")]
        [ReadOnly] public float m_defaultTimeForUpwardsCancel = 0.027f;

        [Header("Sommet du saut (Apex)")]
        [Range(0.5f, 1f)]
        [InspectorName("Seuil de l'apex")]
        [Tooltip("À partir de quel point (0→1) on considère être au sommet du saut. Proche de 1 = seuil très strict")]
        public float m_apexThreshold = 0.97f;
        [InspectorName("Seuil de l'apex (défaut)")]
        [ReadOnly] public float m_defaultApexThreshold = 0.97f;

        [Range(0.01f, 1f)]
        [InspectorName("Durée du flottement")]
        [Tooltip("Temps en secondes où la vélocité est forcée à 0 au sommet du saut. Crée un effet flottant")]
        public float m_apexHangTime = 0.075f;
        [InspectorName("Durée du flottement (défaut)")]
        [ReadOnly] public float m_defaultApexHangTime = 0.075f;

        [Header("Buffer de saut")]
        [Range(0f, 1f)]
        [InspectorName("Fenêtre de buffer")]
        [Tooltip("Si tu appuies sur saut un peu AVANT d'atterrir, le saut se déclenche quand même. Durée en secondes")]
        public float m_jumpBufferTime = 0.125f;
        [InspectorName("Fenêtre de buffer (défaut)")]
        [ReadOnly] public float m_defaultJumpBufferTime = 0.125f;

        [Header("Coyote Time")]
        [Range(0f, 1f)]
        [InspectorName("Durée du coyote time")]
        [Tooltip("Tu peux encore sauter quelques instants APRÈS avoir quitté une plateforme. Durée en secondes")]
        public float m_jumpCoyoteTime = 0.1f;
        [InspectorName("Durée du coyote time (défaut)")]
        [ReadOnly] public float m_defaultJumpCoyoteTime = 0.1f;
        
        [Header("Wall Jump")]
        [InspectorName("Wall Jump activé")]
        [Tooltip("Active ou désactive la capacité de wall jump")]
        public bool m_wallJump = true;

        [InspectorName("Layer des murs")]
        [Tooltip("Le layer Unity utilisé pour détecter les murs")]
        public LayerMask m_wallLayer;

        [InspectorName("Longueur détection mur")]
        [Tooltip("Longueur du BoxCast latéral pour détecter un mur")]
        public float m_wallDetectionRayLength = 0.02f;

        [InspectorName("Force horizontale du wall jump")]
        [Tooltip("Force projetée dans la direction opposée au mur")]
        public float m_wallJumpForceX = 8f;
        [ReadOnly] public float m_defaultWallJumpForceX = 8f;

        [InspectorName("Force verticale du wall jump")]
        [Tooltip("Force vers le haut au moment du wall jump")]
        public float m_wallJumpForceY = 12f;
        [ReadOnly] public float m_defaultWallJumpForceY = 12f;

        [InspectorName("Durée blocage input après wall jump")]
        [Tooltip("Temps en secondes où le joueur ne peut pas contrer la direction du wall jump")]
        [Range(0f, 0.5f)] public float m_wallJumpInputLockTime = 0.15f;
        [ReadOnly] public float m_defaultWallJumpInputLockTime = 0.15f;

        [InspectorName("Multiplicateur gravité wall slide")]
        [Tooltip("Réduit la gravité quand le joueur glisse sur un mur. 0.3 = tombe à 30% de la vitesse normale")]
        [Range(0.01f, 1f)] public float m_wallSlideGravityMultiplier = 0.3f;
        [ReadOnly] public float m_defaultWallSlideGravityMultiplier = 0.3f;

        [Header("Dash")]
        [InspectorName("Dash activé")]
        [Tooltip("Active ou désactive la capacité de dash")]
        public bool m_dash = true;
        [InspectorName("Dash activé (défaut)")]
        [ReadOnly] public bool m_defaultDash = true;

        [InspectorName("Force du dash")]
        [Tooltip("Force appliquée lors du dash")]
        public float m_dashForce = 10f;
        [InspectorName("Force du dash (défaut)")]
        [ReadOnly] public float m_defaultDashForce = 10f;

        [InspectorName("Durée du dash")]
        [Tooltip("Temps en secondes pendant lequel le dash est actif")]
        public float m_dashDuration = 0.2f;
        [InspectorName("Durée du dash (défaut)")]
        [ReadOnly] public float m_defaultDashDuration = 0.2f;

        [InspectorName("Recharge du dash")]
        [Tooltip("Temps en secondes avant de pouvoir redash")]
        public float m_dashCooldown = 1f;
        [InspectorName("Recharge du dash (défaut)")]
        [ReadOnly] public float m_defaultDashCooldown = 1f;
        

        public float Gravity { get; private set; }
        public float InitialJumpVelocity { get; private set; }
        public float AdjustedJumpHeight { get; private set; }

        private void OnValidate()
        {
            UpdateDefaultsEditability();
            CalculateValues();
        }

        private void OnEnable()
        {
            CalculateValues();
        }

        private void UpdateDefaultsEditability()
        {
            
            if (m_editDefaultValues)
            {
                m_defaultMaxHp = m_MaxHp;
                m_defaultAttackDamage = m_attackDamage;
                m_defaultAttackSpeed = m_attackSpeed;
                m_defaultAttackRange = m_attackrange;
                m_defaultProjectileSpeed = m_projectileSpeed;
                m_defaultProjectileLifeTime = m_projectileLifeTime;

                m_defaultMaxWalkSpeed = m_maxWalkSpeed;
                m_defaultGroundAcceleration = m_groundAcceleration;
                m_defaultGroundDeceleration = m_groundDeceleration;
                m_defaultAirAcceleration = m_airAcceleration;
                m_defaultAirDeceleration = m_airDeceleration;
                
                m_wallJumpForceX = m_defaultWallJumpForceX;
                m_wallJumpForceY = m_defaultWallJumpForceY;
                m_wallJumpInputLockTime = m_defaultWallJumpInputLockTime;
                m_wallSlideGravityMultiplier = m_defaultWallSlideGravityMultiplier;

                m_defaultMaxRunSpeed = m_maxRunSpeed;

                m_defaultJumpHeight = m_JumpHeight;
                m_defaultJumpHeightCompensationFactor = m_jumpHeightCompensationFactor;
                m_defaultTimeTillJumpApex = m_timeTillJumpApex;
                m_defaultGravityOnReleaseMultiplier = m_gravityOnReleaseMultiplier;
                m_defaultMaxFallSpeed = m_maxFallSpeed;
                m_defaultNumberOfJumpsAllowed = m_numberOfJumpsAllowed;
                m_defaultTimeForUpwardsCancel = m_timeForUpwardsCancel;
                m_defaultApexThreshold = m_apexThreshold;
                m_defaultApexHangTime = m_apexHangTime;
                m_defaultJumpBufferTime = m_jumpBufferTime;
                m_defaultJumpCoyoteTime = m_jumpCoyoteTime;

                m_defaultDash = m_dash;
                m_defaultDashForce = m_dashForce;
                m_defaultDashDuration = m_dashDuration;
                m_defaultDashCooldown = m_dashCooldown;
            }
        }

        private void CalculateValues()
        {
            AdjustedJumpHeight = m_JumpHeight * m_jumpHeightCompensationFactor;
            Gravity = -(2f * m_JumpHeight) / Mathf.Pow(m_timeTillJumpApex, 2f);
            InitialJumpVelocity = Mathf.Abs(Gravity) * m_timeTillJumpApex;
        }

        public void ResetToDefault()
        {
            m_MaxHp = m_defaultMaxHp;
            m_attackDamage = m_defaultAttackDamage;
            m_attackSpeed = m_defaultAttackSpeed;
            m_attackrange = m_defaultAttackRange;
            m_projectileSpeed = m_defaultProjectileSpeed;
            m_projectileLifeTime = m_defaultProjectileLifeTime;

            m_maxWalkSpeed = m_defaultMaxWalkSpeed;
            m_groundAcceleration = m_defaultGroundAcceleration;
            m_groundDeceleration = m_defaultGroundDeceleration;
            m_airAcceleration = m_defaultAirAcceleration;
            m_airDeceleration = m_defaultAirDeceleration;
            
            m_wallJumpForceX = m_defaultWallJumpForceX;
            m_wallJumpForceY = m_defaultWallJumpForceY;
            m_wallJumpInputLockTime = m_defaultWallJumpInputLockTime;
            m_wallSlideGravityMultiplier = m_defaultWallSlideGravityMultiplier;

            m_maxRunSpeed = m_defaultMaxRunSpeed;

            m_JumpHeight = m_defaultJumpHeight;
            m_jumpHeightCompensationFactor = m_defaultJumpHeightCompensationFactor;
            m_timeTillJumpApex = m_defaultTimeTillJumpApex;
            m_gravityOnReleaseMultiplier = m_defaultGravityOnReleaseMultiplier;
            m_maxFallSpeed = m_defaultMaxFallSpeed;
            m_numberOfJumpsAllowed = m_defaultNumberOfJumpsAllowed;
            m_timeForUpwardsCancel = m_defaultTimeForUpwardsCancel;
            m_apexThreshold = m_defaultApexThreshold;
            m_apexHangTime = m_defaultApexHangTime;
            m_jumpBufferTime = m_defaultJumpBufferTime;
            m_jumpCoyoteTime = m_defaultJumpCoyoteTime;

            m_dash = m_defaultDash;
            m_dashForce = m_defaultDashForce;
            m_dashDuration = m_defaultDashDuration;
            m_dashCooldown = m_defaultDashCooldown;
        }
    }
}