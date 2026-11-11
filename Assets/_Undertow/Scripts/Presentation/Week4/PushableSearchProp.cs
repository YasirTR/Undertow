using UnityEngine;
using Undertow.Interaction;
namespace Undertow.Presentation
{
    [RequireComponent(typeof(Rigidbody),typeof(InteractionTarget))]
    public sealed class PushableSearchProp : MonoBehaviour
    {
        public Camera viewer;
        Rigidbody body; InteractionTarget target; float restTime, cooldown;
        void Awake(){body=GetComponent<Rigidbody>();target=GetComponent<InteractionTarget>();}
        void OnEnable(){if(target==null)target=GetComponent<InteractionTarget>();target.completed.AddListener(Push);}
        void OnDisable(){if(target!=null)target.completed.RemoveListener(Push);}
        void Push(string id,string action)
        {
            if(action!="Used" || Time.time<cooldown || Undertow.UI.MenuController.BlocksGameplay)return;
            cooldown=Time.time+.4f;restTime=Time.time+6;
            body.isKinematic=false;
            Vector3 direction=viewer!=null ? Vector3.ProjectOnPlane(viewer.transform.forward,Vector3.up).normalized : Vector3.forward;
            body.AddForce(direction*.8f+Vector3.up*.2f,ForceMode.VelocityChange);
        }
        void Update()
        {
            if(restTime<=0 || Time.time<restTime || body.isKinematic)return;
            body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero;body.isKinematic=true;restTime=0;
        }
    }
}
