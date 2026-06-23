using System;
using UnityEngine;
using PlayerStatistique.Runtime;

namespace TrigerZoneGivePowerUp.Runtime
{
    public class LoseWallJump : MonoBehaviour
    {
        #region Publics

        #endregion


        #region Unity API

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("BodyCollider") == false) return;
            
            _playerStatistique.m_wallJump=false;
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