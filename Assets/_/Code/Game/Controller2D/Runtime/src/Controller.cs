using System.Collections;
using System.Collections.Generic;
using PlayerStatistique.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controller2D.Runtime
{
    public class Controller : MonoBehaviour
    {
        #region Publics

        public PlayerInput _playerInput;
        
        public static Vector2 m_mouvement;
        public static bool m_jumpWasPressed;
        public static bool m_jumpWasHeld;
        public static bool m_jumpWasReleased;
        public static bool m_runIsHeld;
        
        public bool IsGrounded    => _isGrounded;
        public bool IsWallSliding => _isWallSliding;
        public bool IsJumping     => _isJumping;
        public bool IsFalling     => _isFalling;
        public bool IsWallJumping => _isWallJumping;
        
        public float VerticalVelocity { get; private set; }
        
        private Rigidbody2D _rigidbody2D;

        #endregion


        #region Unity API

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
            
            _moveAction = _playerInput.actions["Move"];
            _jumpAction = _playerInput.actions["Jump"];
            _runAction = _playerInput.actions["Run"];
            
            _isFacingRight = true;
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }
        
        private void Update()
        {
            m_mouvement = _moveAction.ReadValue<Vector2>();
            m_jumpWasPressed = _jumpAction.WasPressedThisFrame();
            m_jumpWasHeld = _jumpAction.IsPressed();
            m_jumpWasReleased = _jumpAction.WasReleasedThisFrame();
            m_runIsHeld = _runAction.IsPressed();

            CounterTimer();
            JumpChecks();
        }

        private void FixedUpdate()
        {
            CollisionChecks();
            Jump();
            WallJump();
            if (_isGrounded)
            {
                Move(_playerStatistique.m_groundAcceleration, _playerStatistique.m_groundDeceleration, m_mouvement);
            }
            else
            {
                Move(_playerStatistique.m_airAcceleration, _playerStatistique.m_airDeceleration, m_mouvement);
            }
        }

        #endregion


        #region Main API

        private void Move(float acceleration, float deceleration, Vector2 moveInput)
        {
            if (_wallJumpInputLockTimer > 0f && Mathf.Sign(moveInput.x) == _wallDirectionX)
                moveInput.x = 0f;
            if (moveInput != Vector2.zero)
            {
                TurnCheck(moveInput);

                Vector2 targetVelocity;
                if (m_runIsHeld)
                {
                    targetVelocity = new Vector2(moveInput.x, 0f) * _playerStatistique.m_maxRunSpeed;
                }
                else
                {
                    targetVelocity = new Vector2(moveInput.x, 0f) * _playerStatistique.m_maxWalkSpeed;
                }

                _moveVelocity = Vector2.Lerp(_moveVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
                _rigidbody2D.linearVelocity = new Vector2(_moveVelocity.x, _rigidbody2D.linearVelocity.y);
            }
            else
            {
                _moveVelocity = Vector2.Lerp(_moveVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);

                if (Mathf.Abs(_moveVelocity.x) < 0.01f)
                {
                    _moveVelocity.x = 0f;
                }

                _rigidbody2D.linearVelocity = new Vector2(_moveVelocity.x, _rigidbody2D.linearVelocity.y);
            }
        }

        private void TurnCheck(Vector2 moveInput)
        {
            if (_isFacingRight && moveInput.x < 0)
            {
                _isFacingRight = false;
            }
            else if (!_isFacingRight && moveInput.x > 0)
            {
                _isFacingRight = true;
            }
        }

        private void CheckIsGrounded()
        {
            Vector2 boxCastOrigin = new Vector2(_feetColider.bounds.center.x, _feetColider.bounds.min.y);
            Vector2 boxCastSize = new Vector2(_feetColider.bounds.size.x, _playerStatistique.m_groundDetectionRayLenght);
            
            _groundHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.down, _playerStatistique.m_groundDetectionRayLenght, _playerStatistique.m_groundLayer);
            _isGrounded = _groundHit.collider != null;
        }

        private void CollisionChecks()
        {
            CheckIsGrounded();
            BumpedHead();
            WallCheck(); 
        }
        
        private void JumpChecks()
        {
            if (m_jumpWasPressed)
            {
                _jumpBufferTimer = _playerStatistique.m_jumpBufferTime;
                _jumpReleasedDuringBuffer = false;
            }

            if (m_jumpWasReleased)
            {
                if (_jumpBufferTimer > 0f)
                {
                    _jumpReleasedDuringBuffer = true;
                }

                if (_isJumping && VerticalVelocity > 0f)
                {
                    if (_isPastApexThreshold)
                    {
                        _isPastApexThreshold = false;
                        _isFastFalling = true;
                        _fastFallTime = _playerStatistique.m_timeForUpwardsCancel;
                        VerticalVelocity = 0f;
                    }
                    else
                    {
                        _isFastFalling = true;
                        _fastFallReleaseSpeed = VerticalVelocity;
                    }
                }
            }

            if (_jumpBufferTimer > 0f && !_isJumping && (_isGrounded || _coyoteTimer > 0f) && !_isWallSliding)
            {
                InitialJump(1);

                if (_jumpReleasedDuringBuffer)
                {
                    _isFastFalling = true;
                    _fastFallReleaseSpeed = VerticalVelocity;
                }
            }
            else if (_jumpBufferTimer > 0f && _isJumping && _numberOfJumpsUsed < _playerStatistique.m_numberOfJumpsAllowed && !_isWallSliding)
            {
                _isFastFalling = false;
                _isPastApexThreshold = false;
                InitialJump(1);
            }
            else if (_jumpBufferTimer > 0f && _isFalling && _numberOfJumpsUsed < _playerStatistique.m_numberOfJumpsAllowed - 1 && !_isWallSliding)
            {
                InitialJump(2);
                _isJumping = true;
            }

            if ((_isJumping || _isFalling) && _isGrounded && VerticalVelocity <= 0f)
            {
                _isJumping = false;
                _isFalling = false;
                _isFastFalling = false;
                _fastFallTime = 0f;
                _isPastApexThreshold = false;
                _numberOfJumpsUsed = 0;

                VerticalVelocity = Physics2D.gravity.y;
            }
        }
        private void WallCheck()
        {
            if (!_playerStatistique.m_wallJump) return;

            Vector2 originLeft  = new Vector2(_bodyColider.bounds.min.x, _bodyColider.bounds.center.y);
            Vector2 originRight = new Vector2(_bodyColider.bounds.max.x, _bodyColider.bounds.center.y);
            Vector2 size        = new Vector2(_playerStatistique.m_wallDetectionRayLength, _bodyColider.bounds.size.y * 0.8f);

            bool wasTouchingLeft  = _isTouchingWallLeft;
            bool wasTouchingRight = _isTouchingWallRight;

            _isTouchingWallLeft  = Physics2D.BoxCast(originLeft,  size, 0f, Vector2.left,  _playerStatistique.m_wallDetectionRayLength, _playerStatistique.m_wallLayer).collider != null;
            _isTouchingWallRight = Physics2D.BoxCast(originRight, size, 0f, Vector2.right, _playerStatistique.m_wallDetectionRayLength, _playerStatistique.m_wallLayer).collider != null;

            if      (_isTouchingWallLeft)  _wallDirectionX = -1;
            else if (_isTouchingWallRight) _wallDirectionX =  1;

            _isWallSliding = !_isGrounded && (_isTouchingWallLeft || _isTouchingWallRight) && VerticalVelocity < 0f;

            bool justTouchedWall = (!wasTouchingLeft && _isTouchingWallLeft) || (!wasTouchingRight && _isTouchingWallRight);
            if (justTouchedWall && _isWallSliding)
                _numberOfJumpsUsed = 0;
        }

        private void InitialJump(int numberOfJumpsUsed)
        {
            if (!_isJumping)
            {
                _isJumping = true;
            }
            _jumpBufferTimer = 0f;
            _numberOfJumpsUsed += numberOfJumpsUsed;
            VerticalVelocity = _playerStatistique.InitialJumpVelocity;
        }

        private void Jump()
        {
            if (_isJumping)
            {
                if (VerticalVelocity >= 0f)
                {
                    _apexPoint = Mathf.InverseLerp(_playerStatistique.InitialJumpVelocity, 0f, VerticalVelocity);

                    if (_apexPoint > _playerStatistique.m_apexThreshold)
                    {
                        if (!_isPastApexThreshold)
                        {
                            _isPastApexThreshold = true;
                            _timePastApexThreshold = 0f;
                        }

                        if (_isPastApexThreshold)
                        {
                            _timePastApexThreshold += Time.fixedDeltaTime;
                            if (_timePastApexThreshold < _playerStatistique.m_apexHangTime)
                            {
                                VerticalVelocity = 0f;
                            }
                            else
                            {
                                VerticalVelocity = -0.01f;
                            }
                        }
                    }
                    else
                    {
                        VerticalVelocity += _playerStatistique.Gravity * Time.fixedDeltaTime;
                        if (_isPastApexThreshold)
                        {
                            _isPastApexThreshold = false;
                        }
                    }
                }
                else if (_isFastFalling)
                {
                    VerticalVelocity += _playerStatistique.Gravity * _playerStatistique.m_gravityOnReleaseMultiplier * Time.fixedDeltaTime;
                }
                else
                {
                    VerticalVelocity += _playerStatistique.Gravity * Time.fixedDeltaTime;
                }

                if (VerticalVelocity < 0f && !_isFalling)
                {
                    _isFalling = true;
                }
            }

            if (!_isGrounded && !_isJumping)
            {
                if (!_isFalling)
                {
                    _isFalling = true;
                }
                VerticalVelocity += _playerStatistique.Gravity * Time.fixedDeltaTime;
            }

            VerticalVelocity = Mathf.Clamp(VerticalVelocity, -_playerStatistique.m_maxFallSpeed, _playerStatistique.InitialJumpVelocity);
            _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, VerticalVelocity);
        }
        private void WallJump()
        {
            if (!_playerStatistique.m_wallJump) return;

            if (_isWallSliding)
            {
                float maxWallSlideSpeed = -(_playerStatistique.m_maxFallSpeed * _playerStatistique.m_wallSlideGravityMultiplier);
                VerticalVelocity = Mathf.Max(VerticalVelocity, maxWallSlideSpeed);
            }

            if (_wallJumpInputLockTimer > 0f)
                _wallJumpInputLockTimer -= Time.fixedDeltaTime;

            if (_isWallJumping && _isGrounded)
                _isWallJumping = false;

            if (_jumpBufferTimer > 0f && _isWallSliding)
            {
                _isWallJumping          = true;
                _isJumping              = true;
                _isFalling              = false;
                _isFastFalling          = false;
                _numberOfJumpsUsed = _playerStatistique.m_numberOfJumpsAllowed;
                _jumpBufferTimer        = 0f;
                _wallJumpInputLockTimer = _playerStatistique.m_wallJumpInputLockTime;

                float directionX = -_wallDirectionX;
                _moveVelocity    = new Vector2(directionX * _playerStatistique.m_wallJumpForceX, 0f);
                VerticalVelocity = _playerStatistique.m_wallJumpForceY;
                _rigidbody2D.linearVelocity = new Vector2(_moveVelocity.x, VerticalVelocity);

                _isFacingRight = directionX > 0;
            }
        }

        private void BumpedHead()
        {
            Vector2 boxCastOrigin = new Vector2(_feetColider.bounds.center.x, _bodyColider.bounds.max.y);
            Vector2 boxCastSize = new Vector2(_feetColider.bounds.size.x * _playerStatistique.m_headWidth, _playerStatistique.m_headDetectionRayLenght);

            _headHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.up, _playerStatistique.m_headDetectionRayLenght, _playerStatistique.m_groundLayer);
            _bumpedHead = _headHit.collider != null;

            if (_bumpedHead && _isJumping && VerticalVelocity > 0f)
            {
                VerticalVelocity = 0f;
                _isFastFalling = true;
                _isPastApexThreshold = false;
                _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, 0f);
            }
        }

        private void CounterTimer()
        {
            _jumpBufferTimer -= Time.deltaTime;

            if (!_isGrounded)
            {
                _coyoteTimer -= Time.deltaTime;
            }
            else
            {
                _coyoteTimer = _playerStatistique.m_jumpCoyoteTime; 
            }
        }

        #endregion


        #region Private and Protected
        
        [Header("References")]
        [SerializeField] private Statistique _playerStatistique;
        [SerializeField] private Collider2D _feetColider;
        [SerializeField] private Collider2D _bodyColider;
        
        private Vector2 _moveVelocity;
        private bool _isFacingRight;
        
        private RaycastHit2D _groundHit;
        private RaycastHit2D _headHit;
        
        private bool _isGrounded;
        private bool _bumpedHead;

        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _runAction;
        
        private bool _isJumping;
        private bool _isFastFalling;
        private bool _isFalling;
        private float _fastFallTime;
        private float _fastFallReleaseSpeed;
        private int _numberOfJumpsUsed;
        
        private bool _isTouchingWallLeft;
        private bool _isTouchingWallRight;
        private bool _isWallSliding;
        private bool _isWallJumping;
        private float _wallJumpInputLockTimer;
        private int _wallDirectionX; 

        private float _apexPoint;
        private float _timePastApexThreshold;
        private bool _isPastApexThreshold;
        
        private float _jumpBufferTimer;
        private bool _jumpReleasedDuringBuffer;
        
        private float _coyoteTimer;

        #endregion
    }
}