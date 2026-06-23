using UnityEngine;
using Controller2D.Runtime;

namespace PirateAnimator.Runtime
{
    public class PlayerAnimator : MonoBehaviour
    {

        #region Unity API

        private void Awake()
        {
            _controller = GetComponent<Controller>();
        }

        private void Update()
        {
            FlipSprite();
            UpdateAnimator();
        }

        #endregion


        #region Main API

        private void FlipSprite()
        {
            if (Controller.m_mouvement.x != 0)
                _spriteRenderer.flipX = Controller.m_mouvement.x < 0;
        }

        private void UpdateAnimator()
        {
            _animator.SetBool(_isGrounded,   _controller.IsGrounded);
            _animator.SetBool(_isJumping,    _controller.IsJumping);
            _animator.SetBool(_isFalling,    _controller.IsFalling);
            _animator.SetBool(_isRunning,    Controller.m_runIsHeld && Controller.m_mouvement.x != 0);
            _animator.SetFloat(_velocityX,   Mathf.Abs(Controller.m_mouvement.x));
        }

        #endregion


        #region Private and Protected

        [Header("References")]
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private Controller _controller;

        private static readonly int _isGrounded  = Animator.StringToHash("isGrounded");
        private static readonly int _isJumping   = Animator.StringToHash("isJumping");
        private static readonly int _isFalling   = Animator.StringToHash("isFalling");
        private static readonly int _isRunning   = Animator.StringToHash("isRunning");
        private static readonly int _velocityX   = Animator.StringToHash("velocityX");

        #endregion
    }
}