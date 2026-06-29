using UnityEngine;
using PrimeTween;

namespace CubeIsRotated.Runtime
{
    public class Rotation : MonoBehaviour
    {
    //     #region Publics
    //
    //     public float RotationYSpeed = 1f ;
    //     public float RotationYTime = 5f;
    //     public float WaitTime = 3;
    //     public float ScaleReduceSpeed = 1f;
    //     public float WaitScaleReduceTime = 3f;
    //     
    //     public Color couleurDebut = Color.white;
    //     public Color couleurFin = Color.red;
    //     public float dureeTransition = 2.0f;
    //     
    //     
    //
    //     #endregion
    //
    //
    //     #region Unity API
    //
    //     private void Start()
    //     {
    //         _initialScale = transform.localScale;
    //         
    //         objetRenderer = GetComponent<Renderer>();
    //         if (objetRenderer != null)
    //         {
    //             objetRenderer.material.color = couleurDebut;
    //         }
    //         
    //     }
    //
    //     private void Update()
    //     {
    //         WaitTime -= Time.deltaTime;
    //         
    //         
    //         if(RotationYTime >= 0 && WaitTime <=0)
    //         {
    //             RotationYTime -= Time.deltaTime;
    //             transform.Rotate(0, RotationYSpeed * Time.deltaTime, 0);
    //         }
    //         
    //         Vector3 current = transform.localScale;
    //         Vector3 target = _initialScale * 0.5f;
    //
    //         if (WaitScaleReduceTime >= 0 && current != target && WaitTime <= -6)
    //         {
    //             WaitScaleReduceTime -= Time.deltaTime;
    //             transform.localScale = Vector3.MoveTowards(current, target, ScaleReduceSpeed * Time.deltaTime);
    //         }
    //
    //         if (tempsPasse < dureeTransition  && WaitTime <= -9)
    //         {
    //             tempsPasse += Time.deltaTime;
    //         
    //             float progression = tempsPasse / dureeTransition;
    //         
    //             objetRenderer.material.color = Color.Lerp(couleurDebut, couleurFin, progression);
    //
    //         }
    //         if (WaitTime <= -11)
    //         {
    //             Debug.Log("magnifique");
    //         }
    //         
    //         
    //         
    //
    //     }
    //
    //     #endregion
    //
    //
    //     #region Main API
    //
    //     #endregion
    //
    //
    //     #region Private and Protected
    //
    //     private Vector3 _initialScale;
    //     private Color _initialColor;
    //     
    //     private float tempsPasse = 0f;
    //     private Renderer objetRenderer;
    //     
    //     #endregion
    
        public float _rotationDuration = 5f;
        public float _scaleDuration = 5f;
        public TweenSettings<Quaternion> RotationSettings;

    private void Start()
    {
        var sequence = Sequence.Create();
        
        sequence.Chain(Tween.Rotation(transform, RotationSettings));
        sequence.ChainDelay(2); // meme que startDelay mais hors de l' animation
        
        sequence.Chain(Tween.Scale(transform, Vector3.one * 0.5f, _scaleDuration, Ease.InCubic));
      
    }
    
    
    
    
     }
}