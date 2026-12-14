using UnityEngine;
using System;
namespace PhysicsLab2D {
 public class PhysicsLab : MonoBehaviour {
  Action[] resets=new Action[8];
  string[] names={"Hinge Joint 2D","Spring Joint 2D","Slider Joint 2D","Distance Joint 2D","Area Effector 2D","Buoyancy Effector 2D","Platform Effector 2D","Surface Effector 2D"};
  string[] descriptions={"Pendulo","Mola elastica","Plataforma deslizante","Distancia fixa","Corrente de vento","Flutuacao na agua","Plataforma unilateral","Esteira transportadora"};
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot(){if(FindFirstObjectByType<PhysicsLab>()==null)new GameObject("Physics Lab 2D").AddComponent<PhysicsLab>();}
  void Start(){var cam=Camera.main;if(cam==null){cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";}cam.transform.position=new Vector3(0,0,-10);cam.transform.rotation=Quaternion.identity;cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.035f,.06f,.11f); Fit();
   for(int i=0;i<8;i++){var c=Center(i);var g=new GameObject(names[i]);g.transform.SetParent(transform,false);PhysicsLabSpriteFactory.CreateVisualObject("Panel",g.transform,PhysicsLabSpriteFactory.SquareSprite,new Color(.10f,.16f,.24f),c,new Vector3(6.6f,6.5f,1),-10);
    switch(i){case 0:var a=g.AddComponent<HingeJointDemo>();a.Initialize(c);resets[i]=a.ResetDemo;break;case 1:var b=g.AddComponent<SpringJointDemo>();b.Initialize(c);resets[i]=b.ResetDemo;break;case 2:var d=g.AddComponent<SliderJointDemo>();d.Initialize(c);resets[i]=d.ResetDemo;break;case 3:var f=g.AddComponent<DistanceJointDemo>();f.Initialize(c);resets[i]=f.ResetDemo;break;case 4:var h=g.AddComponent<AreaEffectorDemo>();h.Initialize(c);resets[i]=h.ResetDemo;break;default:var e=g.AddComponent<ExtraEffectorDemo>();e.Initialize(c,i-5);resets[i]=e.ResetDemo;break;}
   }
  }
  Vector3 Center(int i){return new Vector3((i%4-1.5f)*7,(i<4?3.65f:-3.65f),0);}
  void Fit(){var c=Camera.main;if(c!=null)c.orthographicSize=Mathf.Max(8.8f,14.5f/c.aspect);}
  void Update(){Fit();}
  void OnGUI(){var cam=Camera.main;if(cam==null)return;var title=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Max(12,Screen.height/30),fontStyle=FontStyle.Bold};title.normal.textColor=Color.white;GUI.Label(new Rect(0,0,Screen.width,Screen.height*.07f),"PHYSICS LAB 2D | Atividade 09",title);
   var label=new GUIStyle(title){fontSize=Mathf.Max(10,Mathf.Min(Screen.width/65,Screen.height/43))};var sub=new GUIStyle(label){fontStyle=FontStyle.Normal,fontSize=Mathf.Max(9,label.fontSize-2)};
   for(int i=0;i<8;i++){var p=cam.WorldToScreenPoint(Center(i)+Vector3.up*2.8f);float w=Screen.width/4f;label.normal.textColor=i<4?Color.cyan:new Color(.5f,1,.65f);GUI.Label(new Rect(p.x-w/2,Screen.height-p.y-10,w,24),names[i],label);var q=cam.WorldToScreenPoint(Center(i)-Vector3.up*2.85f);GUI.Label(new Rect(q.x-w/2,Screen.height-q.y-10,w,24),descriptions[i],sub);}
   if(GUI.Button(new Rect(Screen.width/2-90,Screen.height-36,180,30),"Reiniciar simulacao"))foreach(var r in resets)r?.Invoke();
  }
 }
}
