using UnityEngine;
namespace PhysicsLab2D {
 public class ExtraEffectorDemo : MonoBehaviour {
  Vector3 center; int kind; Rigidbody2D[] bodies; Vector2[] spawn; float timer;
  GameObject Shape(string n, Vector2 p, Vector2 size, Color color, bool dynamic=false, bool trigger=false) {
   var g=new GameObject(n); g.transform.SetParent(transform,false); g.transform.position=center+(Vector3)p;
   var c=g.AddComponent<BoxCollider2D>(); c.size=size; c.isTrigger=trigger;
   if(dynamic) { var r=g.AddComponent<Rigidbody2D>(); r.mass=.3f; }
   PhysicsLabSpriteFactory.CreateVisualObject("Visual",g.transform,PhysicsLabSpriteFactory.SquareSprite,color,Vector3.zero,new Vector3(size.x,size.y,1),dynamic?4:2); return g;
  }
  public void Initialize(Vector3 c,int type) {
   center=c; kind=type; var gray=new Color(.35f,.48f,.62f); var gold=new Color(1,.72f,.2f);
   if(kind==0) {
    var water=Shape("Water",new Vector2(0,-.65f),new Vector2(4.6f,2.3f),new Color(.1f,.55f,.95f,.45f),false,true);
    water.GetComponent<BoxCollider2D>().usedByEffector=true; var e=water.AddComponent<BuoyancyEffector2D>(); e.surfaceLevel=1.15f; e.density=2; e.linearDamping=2; e.angularDamping=1;
    Shape("Floor",new Vector2(0,-1.9f),new Vector2(4.8f,.2f),gray);
    foreach(int s in new[]{-1,1}) Shape("Wall",new Vector2(s*2.4f,-.25f),new Vector2(.2f,3.4f),gray);
    spawn=new[]{new Vector2(-1,1.6f),new Vector2(1,2f)};
   } else if(kind==1) {
    var p=Shape("OneWay",Vector2.zero,new Vector2(4.5f,.25f),new Color(.2f,.9f,.55f)); p.GetComponent<BoxCollider2D>().usedByEffector=true; var e=p.AddComponent<PlatformEffector2D>(); e.useOneWay=true; e.surfaceArc=180;
    spawn=new[]{new Vector2(0,-1.7f)};
   } else {
    var p=Shape("Conveyor",new Vector2(0,-1.2f),new Vector2(4.8f,.35f),gray); p.GetComponent<BoxCollider2D>().usedByEffector=true; var e=p.AddComponent<SurfaceEffector2D>(); e.speed=2.5f; e.forceScale=1;
    for(int i=-2;i<=2;i++) { var a=PhysicsLabSpriteFactory.CreateVisualObject("Arrow",transform,PhysicsLabSpriteFactory.ArrowSprite,Color.cyan,center+new Vector3(i*.85f,-1.2f,0),new Vector3(.45f,.45f,1),3); a.transform.rotation=Quaternion.Euler(0,0,-90); }
    spawn=new[]{new Vector2(-1.7f,-.4f),new Vector2(-.6f,.5f)};
   }
   bodies=new Rigidbody2D[spawn.Length]; for(int i=0;i<spawn.Length;i++) bodies[i]=Shape("Body"+i,spawn[i],new Vector2(.65f,.65f),gold,true).GetComponent<Rigidbody2D>(); ResetDemo();
  }
  public void ResetDemo(){timer=0; for(int i=0;i<bodies.Length;i++){var r=bodies[i]; r.position=(Vector2)center+spawn[i];r.rotation=0;r.linearVelocity=kind==1?Vector2.up*9:Vector2.zero;r.angularVelocity=0;}}
  void FixedUpdate(){if(bodies==null)return;timer+=Time.fixedDeltaTime; if(kind==1 && timer>3 || kind==0 && timer>8){ResetDemo();return;} for(int i=0;i<bodies.Length;i++){var r=bodies[i];var p=r.position-(Vector2)center;if(Mathf.Abs(p.x)>2.9f || p.y< -2.7f || p.y>3f){r.position=(Vector2)center+spawn[i];r.linearVelocity=Vector2.zero;r.angularVelocity=0;r.rotation=0;}}}
 }
}

