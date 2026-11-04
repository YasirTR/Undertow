using UnityEngine;
using Undertow.Interaction;
namespace Undertow.Presentation
{
    public sealed class SearchPhysicsSpill : MonoBehaviour
    {
        public InteractionTarget drawer;
        public PhasePresentation presentation;
        public Rigidbody[] props;
        public float settleAfter = 7f;
        public bool HasSpilled { get; private set; }
        Vector3[] positions; Quaternion[] rotations; float elapsed;
        void Awake()
        {
            positions = new Vector3[props.Length]; rotations = new Quaternion[props.Length];
            for (int i=0;i<props.Length;i++) { positions[i]=props[i].transform.localPosition; rotations[i]=props[i].transform.localRotation; }
            ResetSpill();
        }
        void OnEnable() { if (drawer != null) drawer.completed.AddListener(OnInteraction); }
        void OnDisable() { if (drawer != null) drawer.completed.RemoveListener(OnInteraction); }
        void OnInteraction(string id,string action) { if (action == "Opened" && presentation.Stage == VisualStage.Search) Spill(); }
        public void Spill()
        {
            if (HasSpilled) return;
            HasSpilled = true; elapsed = 0;
            for (int i=0;i<props.Length;i++)
            {
                var body=props[i]; body.gameObject.SetActive(true); body.isKinematic=false;
                body.AddForce(new Vector3((i-1)*.12f,.08f,-.55f),ForceMode.VelocityChange);
                body.AddTorque(new Vector3(.5f,i*.25f,.1f),ForceMode.VelocityChange);
            }
        }
        void Update()
        {
            if (!HasSpilled || Undertow.UI.MenuController.BlocksGameplay) return;
            elapsed += Time.deltaTime;
            if (elapsed < settleAfter) return;
            foreach (var body in props) { if(body.isKinematic)continue; body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; body.Sleep(); body.isKinematic=true; }
            enabled=false;
        }
        public void ResetSpill()
        {
            if (positions == null) return;
            HasSpilled=false; elapsed=0; enabled=true;
            for(int i=0;i<props.Length;i++)
            {
                var body=props[i]; body.isKinematic=false; body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; body.isKinematic=true;
                body.transform.localPosition=positions[i]; body.transform.localRotation=rotations[i]; body.gameObject.SetActive(false);
            }
        }
    }
}
