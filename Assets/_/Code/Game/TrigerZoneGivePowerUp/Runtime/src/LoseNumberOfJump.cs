using PlayerStatistique.Runtime;
using UnityEngine;

namespace TrigerZoneGivePowerUp.Runtime
{
    public class LoseNumberOfJump : MonoBehaviour
    {
        #region Publics

        #endregion


        #region Unity API

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("BodyCollider") == false) return;
            
            _playerStatistique.m_numberOfJumpsAllowed -= 1;
            Destroy(gameObject);
        }

        #endregion


        #region Main API

        #endregion


        #region Private and Protected
        
        [SerializeField] private Statistique _playerStatistique;

        #endregion
    }
}