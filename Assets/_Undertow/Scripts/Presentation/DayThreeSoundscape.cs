using System.Collections.Generic;
using Undertow.UI;
using UnityEngine;

namespace Undertow.Presentation
{
    /// <summary>Quiet procedural stand-ins for day-three breathing, ticking and tinnitus.</summary>
    public sealed class DayThreeSoundscape : MonoBehaviour
    {
        [Range(0,1)] public float level=.22f;
        private readonly List<AudioSource> sources=new List<AudioSource>();
        private readonly List<AudioClip> clips=new List<AudioClip>();
        public int SoundCount => sources.Count;
        private void Awake()
        {
            const int rate=22050, seconds=12;
            var random=new System.Random(318);
            for(int kind=0;kind<3;kind++)
            {
                var samples=new float[rate*seconds]; float smooth=0;
                for(int i=0;i<samples.Length;i++)
                {
                    float t=(float)i/rate;
                    if(kind==0)
                    {
                        smooth=Mathf.Lerp(smooth,(float)random.NextDouble()*2-1,.12f);
                        float breath=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI*.5f)),1.7f);
                        samples[i]=smooth*breath*.25f;
                    }
                    else if(kind==1)
                    {
                        float phase=t%1f;
                        samples[i]=Mathf.Sin(phase*2*Mathf.PI*1100)*Mathf.Exp(-phase*100)*.2f;
                    }
                    else samples[i]=Mathf.Sin(t*2*Mathf.PI*2800)*.025f*(.8f+.2f*Mathf.Sin(t*Mathf.PI/3));
                }
                var clip=AudioClip.Create(kind==0?"Day3_Breathing":kind==1?"Day3_Clock":"Day3_Tinnitus",samples.Length,1,rate,false);
                clip.SetData(samples,0); clips.Add(clip);
                var go=new GameObject(clip.name); go.transform.SetParent(transform,false);
                var source=go.AddComponent<AudioSource>(); source.clip=clip; source.loop=true; source.playOnAwake=false; source.spatialBlend=0;
                var settings=go.AddComponent<SettingsAudioSource>(); settings.channel=SettingsAudioSource.Channel.Effects; settings.baseVolume=level; settings.Apply();
                sources.Add(source); source.Play();
            }
        }
        public void StopSounds() { foreach(var source in sources) if(source!=null) source.Stop(); }
        private void OnDestroy() { StopSounds(); foreach(var clip in clips) if(clip!=null) Destroy(clip); }
    }
}
