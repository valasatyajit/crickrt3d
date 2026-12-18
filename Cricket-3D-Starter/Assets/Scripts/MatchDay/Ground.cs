using UnityEngine;
using System.Collections.Generic;

namespace MatchDay
{
    public sealed partial class MatchController
    {
        Transform ball, bat, batter, partner, bowler, marker;
        readonly Transform[] fielders = new Transform[10];
        readonly Vector3[] positions = {
            new Vector3(0,0,14), new Vector3(8,0,19), new Vector3(-13,0,12),
            new Vector3(26,0,0), new Vector3(-24,0,-4), new Vector3(13,0,-16),
            new Vector3(-16,0,-20), new Vector3(40,0,-30), new Vector3(-42,0,-31),
            new Vector3(1,0,-51)
        };
        readonly Dictionary<string,Material> palette = new Dictionary<string,Material>();
        AudioSource speaker;
        AudioClip thud, crack, chime;
        Light keyLight;
        GameObject nets;
        Transform deliveryArm;
        Material Paint(string hex)
        {
            if (!palette.TryGetValue(hex,out var m))
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                m = new Material(shader);
                ColorUtility.TryParseHtmlString("#"+hex,out var color);
                m.color = color;
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness",.16f);
                palette[hex] = m;
            }
            return m;
        }
        Transform Part(Transform parent,PrimitiveType kind,Vector3 at,Vector3 scale,string color)
        {
            var o = GameObject.CreatePrimitive(kind);
            Destroy(o.GetComponent<Collider>());
            o.transform.SetParent(parent,false);
            o.transform.localPosition = at;
            o.transform.localScale = scale;
            o.GetComponent<Renderer>().sharedMaterial = Paint(color);
            return o.transform;
        }
        Transform Block(Transform parent,Vector3 at,Vector3 size,string shade)
            => Part(parent,PrimitiveType.Cube,at,size,shade);
        Transform Player(string role,Vector3 at,string kit,bool helmet)
        {
            var p = new GameObject(role).transform;
            p.SetParent(transform,false);
            p.position = at;
            Part(p,PrimitiveType.Capsule,new Vector3(0,1.17f,0),new Vector3(.43f,.37f,.32f),kit);
            Part(p,PrimitiveType.Sphere,new Vector3(0,1.65f,0),new Vector3(.265f,.315f,.28f),"A66746");
            Part(p,PrimitiveType.Sphere,new Vector3(0,1.75f,0),new Vector3(.30f,helmet ? .26f : .16f,.32f),kit);
            Block(p,new Vector3(0,1.72f,-.105f),new Vector3(.29f,.035f,.27f),kit);
            for(int i=-1;i<=1;i+=2)
            {
                var leg = Part(p,PrimitiveType.Capsule,new Vector3(i*.137f,.52f,0),new Vector3(.18f,.46f,.19f),kit);
                leg.localRotation = Quaternion.Euler(0,0,i*6);
                Block(p,new Vector3(i*.17f,.065f,-.045f),new Vector3(.18f,.13f,.31f),"F1F4E9");
                if (helmet) Block(p,new Vector3(i*.155f,.34f,-.104f),new Vector3(.175f,.49f,.08f),"EBECDD");
                var arm = new GameObject("Shoulder").transform;
                arm.SetParent(p,false);
                arm.localPosition = new Vector3(i*.23f,1.38f,0);
                if (role=="Bowler" && i==1) deliveryArm = arm;
                Part(arm,PrimitiveType.Capsule,new Vector3(0,-.14f,0),new Vector3(.14f,.18f,.16f),kit);
                Part(arm,PrimitiveType.Capsule,new Vector3(-i*.015f,-.395f,-.08f),new Vector3(.11f,.18f,.12f),"A66746")
                    .localRotation = Quaternion.Euler(32,0,-i*15);
            }
            return p;
        }
        void BuildGround()
        {
            view.nearClipPlane = .08f;
            view.farClipPlane = 360;
            view.clearFlags = CameraClearFlags.SolidColor;
            keyLight = FindFirstObjectByType<Light>();
            Block(transform,new Vector3(0,-.11f,0),new Vector3(180,.2f,180),"398351");
            for(int i=-7;i<=7;i++)
                Block(transform,new Vector3(i*10,0,0),new Vector3(5,.012f,150),"428F55");
            Block(transform,new Vector3(0,.014f,0),new Vector3(3.05f,.026f,22),"C4A373");
            for(int i=-1;i<=1;i+=2)
            {
                Block(transform,new Vector3(0,.03f,i*8.84f),new Vector3(3.6f,.006f,.05f),"FCFCF0");
                Block(transform,new Vector3(0,.03f,i*10.06f),new Vector3(2.64f,.006f,.05f),"FCFCF0");
                for(int k=-1;k<=1;k++)
                {
                    Part(transform,PrimitiveType.Cylinder,new Vector3(k*.096f,.385f,i*10.06f),
                        new Vector3(.039f,.355f,.039f),"FDEAD4");
                    if (k!=0) Block(transform,new Vector3(k*1.32f,.03f,i*10.1f),new Vector3(.04f,.01f,2.52f),"FCFCF0");
                }
                Block(transform,new Vector3(0,.75f,i*10.06f),new Vector3(.235f,.024f,.024f),"FFBC46");
            }
            for (int i=0;i<72;i++)
            {
                var rot = Quaternion.Euler(0,5*i,0);
                Block(transform,rot*new Vector3(0,.06f,Boundary),new Vector3(5.53f,.12f,.15f),"FAEDC5").rotation=rot;
                if(!stand)
                    Block(transform,rot*new Vector3(0,2,72),new Vector3(6.32f,4,1),i%2==0?"123359":"197981").rotation=rot;
            }
            if (stand) for(int i=0;i<12;i++) Instantiate(stand,Vector3.zero,Quaternion.Euler(0,i*30,0),transform);
            batter = Player("Striker",Vector3.zero,"164BA4",true);
            partner = Player("Partner",Vector3.zero,"164BA4",true);
            bowler = Player("Bowler",new Vector3(.77f,0,-9),"B63428",false);
            bowler.rotation = Quaternion.Euler(0,180,0);
            for(int i=0;i<fielders.Length;i++)
            {
                fielders[i] = Player(i==0?"Keeper":"Fielder",positions[i],"B63428",false);
                fielders[i].rotation = Quaternion.LookRotation(positions[i]-Vector3.forward*9);
            }
            bat = new GameObject("Grip").transform;
            bat.SetParent(batter,false);
            bat.localPosition = new Vector3(-.31f,.98f,-.2f);
            if (batAsset) Instantiate(batAsset,bat,false);
            else
            {
                Block(bat,new Vector3(0,-.46f,0),new Vector3(.115f,.6f,.065f),"F2C88E");
                Block(bat,new Vector3(0,-.12f,0),new Vector3(.04f,.34f,.04f),"0A1932");
            }
            ball = ballAsset ? Instantiate(ballAsset,transform).transform :
                Part(transform,PrimitiveType.Sphere,Vector3.zero,Vector3.one*.073f,"DD263D");
            marker = Part(transform,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.55f,.008f,.55f),"FFF023");
            nets = new GameObject("Nets | side guides");
            nets.transform.SetParent(transform,false);
            for(int side=-1;side<=1;side+=2)
            {
                for(int z=-11;z<=13;z+=6)
                    Block(nets.transform,new Vector3(side*3,1.7f,z),new Vector3(.065f,3.4f,.065f),"16483B");
                for(int h=1;h<=8;h++)
                    Block(nets.transform,new Vector3(side*3,h*.425f,1),new Vector3(.012f,.012f,24),"A9CBC0");
            }
            speaker = gameObject.AddComponent<AudioSource>();
            thud = Tone(122,.09f);
            crack = Tone(490,.12f);
            chime = Tone(740,.33f);
        }
        void SetLight()
        {
            view.backgroundColor = night ? new Color(.022f,.06f,.155f) : new Color(.48f,.76f,.91f);
            if (keyLight) keyLight.color = night ? new Color(.58f,.68f,1) : new Color(1,.94f,.84f);
        }
        void AnimatePlayers()
        {
            float progress = Mathf.Clamp01(elapsed/.4f);
            deliveryArm.localRotation = Quaternion.Euler(175-220*progress,0,0);
            bowler.position = new Vector3(.45f,0,-9+1.3f*progress);
            if (chosen>=0 && hit)
            {
                var f = fielders[chosen];
                Vector3 back = f.position-new Vector3(pos.x,0,pos.z);
                if(back.sqrMagnitude>.01f) f.rotation = Quaternion.LookRotation(back);
            }
        }
        void ResetPlayers()
        {
            deliveryArm.localRotation = Quaternion.Euler(175,0,0);
            bowler.position = new Vector3(.45f,0,-9);
            batter.position = new Vector3(.4f,0,9);
            partner.position = new Vector3(-.85f,0,-8.8f);
            for(int i=0;i<fielders.Length;i++)
            {
                fielders[i].position = positions[i];
                fielders[i].rotation = Quaternion.LookRotation(positions[i]-Vector3.forward*9);
            }
        }
        void SetCamera()
        {
            view.fieldOfView = 45;
            view.transform.position = batting ? new Vector3(-.6f,2.55f,14.3f) : new Vector3(-1,3.45f,-15);
            view.transform.LookAt(new Vector3(0,.5f,batting ? 3 : -2));
        }
        void FollowBall()
        {
            Vector3 target = ball.position;
            var offset = phase == Phase.Replay ? new Vector3(5,3,6) : new Vector3(-3,5,9);
            view.transform.position = Vector3.Lerp(view.transform.position,target+offset,1-Mathf.Exp(-6*Time.deltaTime));
            view.transform.LookAt(target+Vector3.up*.25f);
        }
        AudioClip Tone(float hz,float duration)
        {
            var pcm = new float[(int)(22050*duration)];
            for(int i=0;i<pcm.Length;i++)
            {
                float t = i/22050f;
                pcm[i] = .33f*Mathf.Exp(-6*t/duration)*Mathf.Sin(6.283185f*hz*t);
            }
            var clip = AudioClip.Create("Match cue",pcm.Length,1,22050,false);
            clip.SetData(pcm,0);
            return clip;
        }
        void Cue(AudioClip clip) { if (sound) speaker.PlayOneShot(clip); }
        void OnDestroy()
        {
            Application.targetFrameRate = previousCap;
            foreach (var m in palette.Values) Destroy(m);
            if(thud) Destroy(thud);
            if(crack) Destroy(crack);
            if(chime) Destroy(chime);
        }
    }
}
