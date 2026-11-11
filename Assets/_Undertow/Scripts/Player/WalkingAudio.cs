using UnityEngine;
using Undertow.UI;
namespace Undertow.Player {
[RequireComponent(typeof(CharacterController),typeof(AudioSource))]
public sealed class WalkingAudio : MonoBehaviour {
 public AudioClip clip;
 [Range(0,1)] public float volume=.45f;
 CharacterController controller; AudioSource source; Vector3 previous;
 void Awake(){controller=GetComponent<CharacterController>();source=GetComponent<AudioSource>();source.clip=clip;source.loop=true;source.playOnAwake=false;source.spatialBlend=0;previous=transform.position;}
 void LateUpdate(){var delta=transform.position-previous;previous=transform.position;delta.y=0;
 bool moving=controller.enabled&&controller.isGrounded&&Time.timeScale>0&&Time.deltaTime>0&&delta.magnitude/Time.deltaTime>.12f&&delta.magnitude<1&&!MenuController.BlocksGameplay;
 source.volume=volume*MenuSettings.Effects;
 if(moving&&clip){if(!source.isPlaying)source.Play();}else if(source.isPlaying)source.Stop();
 }
 void OnDisable(){if(source)source.Stop();}
}
}