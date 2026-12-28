using UnityEngine;
using System.Collections.Generic;

public class Rush : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){new GameObject("Coast Rush").AddComponent<Rush>();}
 Camera cam;
 Transform hero;
 Transform[] arms=new Transform[2], thighs=new Transform[2], calves=new Transform[2];
 AudioSource bed,fx;
 AudioClip[] clips=new AudioClip[8];
 Texture2D cover;
 float metres, phase, air, slide, crash, glow;
 int lane, water, region=-1;
 bool running,paused;
 Vector2 down;
 string[] names={"Amalfi Coast","Pine Forest","Red Canyon","Alpine Pass","Tokyo Nights"};
 string[] skies={"64CEFC","90CEB1","FFAC69","B1DDF6","493170"};
 string[] earth={"14ACBD","63964B","DA8154","EFF9FF","27254E"};
 Transform ground;
 List<Transform> marks=new List<Transform>();
 List<Transform> sides=new List<Transform>();
 class Row { public float z; public int free; public int[] kind=new int[3]; public Transform[] gates=new Transform[3], bottles=new Transform[5]; }
 List<Row> rows=new List<Row>();
 Dictionary<string,Material> mats=new Dictionary<string,Material>();
 Color Col(string hex){Color c; ColorUtility.TryParseHtmlString("#"+hex,out c);return c;}
 Transform Shape(Transform parent,PrimitiveType type,string color,Vector3 at,Vector3 size){
  var obj=GameObject.CreatePrimitive(type);
  Destroy(obj.GetComponent<Collider>());
  var tr=obj.transform;tr.SetParent(parent,false);tr.localPosition=at;tr.localScale=size;
  if(!mats.ContainsKey(color)){
   var m=new Material(Shader.Find("Standard"));m.color=Col(color);m.SetFloat("_Glossiness",.23f);mats[color]=m;
  }
  obj.GetComponent<Renderer>().sharedMaterial=mats[color];return tr;
 }
 Transform Box(Transform p,string c,float x,float y,float z,float w,float h,float l){
  return Shape(p,PrimitiveType.Cube,c,new Vector3(x,y,z),new Vector3(w,h,l));
 }
 Transform Joint(Transform parent,float x,float y){
  var tr=new GameObject("Joint").transform;tr.SetParent(parent,false);tr.localPosition=new Vector3(x,y,0);return tr;
 }
 void Limb(Transform p,string c,float length,float width){
  Shape(p,PrimitiveType.Capsule,c,Vector3.down*length*.5f,new Vector3(width,length*.59f,width));
 }
 void Athlete(){
  hero=Joint(null,0,0);
  var hips=Joint(hero,0,.96f);
  Limb(Joint(hips,0,.64f),"F84321",.65f,.48f);
  Limb(Joint(hips,0,.1f),"162039",.24f,.45f);
  Shape(hips,PrimitiveType.Sphere,"9D583A",Vector3.up*.79f,new Vector3(.34f,.42f,.36f));
  Shape(hips,PrimitiveType.Sphere,"211A21",Vector3.up*.89f,new Vector3(.37f,.3f,.4f));
  Box(hips,"FFFFFF",0,.46f,-.241f,.16f,.038f,.014f);
  Box(hips,"FFFFFF",.02f,.35f,-.241f,.04f,.22f,.014f).localRotation=Quaternion.Euler(0,0,-22);
  for(int i=0;i<2;i++){
   int sign=i*2-1;
   arms[i]=Joint(hips,.275f*sign,.54f);Limb(arms[i],"A75B38",.34f,.138f);
   var elbow=Joint(arms[i],0,-.32f);elbow.localRotation=Quaternion.Euler(-78,0,0);Limb(elbow,"C67E52",.34f,.115f);
   thighs[i]=Joint(hips,sign*.12f,0);Limb(thighs[i],"995235",.48f,.19f);Limb(thighs[i],"18213A",.26f,.218f);
   calves[i]=Joint(thighs[i],0,-.46f);Limb(calves[i],"AC6847",.43f,.145f);
   Box(calves[i],"FFFFFF",0,-.4f,.055f,.16f,.12f,.31f);
   Box(calves[i],"FF4723",0,-.46f,.055f,.16f,.035f,.31f);
  }
 }
 void Start(){
  Application.targetFrameRate=60;
  foreach(var old in Camera.allCameras)old.gameObject.SetActive(false);
  foreach(var l in FindObjectsOfType<Light>())l.enabled=false;
  cam=new GameObject("Follow").AddComponent<Camera>();cam.gameObject.AddComponent<AudioListener>();
  cam.clearFlags=CameraClearFlags.SolidColor;cam.fieldOfView=61;
  var sun=new GameObject("Golden hour").AddComponent<Light>();sun.type=LightType.Directional;
  sun.transform.rotation=Quaternion.Euler(41,-38,0);sun.shadows=LightShadows.Soft;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.66f,.75f);
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=25;RenderSettings.fogEndDistance=85;
  cover=Resources.Load<Texture2D>("cover");
  for(int i=0;i<8;i++)clips[i]=Resources.Load<AudioClip>("sfx"+i);
  bed=gameObject.AddComponent<AudioSource>();bed.loop=true;bed.volume=.35f;fx=gameObject.AddComponent<AudioSource>();
  ground=Box(null,earth[0],0,-.32f,40,200,.3f,118);
  Box(null,"414452",0,-.1f,40,6.8f,.2f,118);
  for(int i=0;i<32;i++)foreach(int sign in new[]{-1,1}){
   marks.Add(Box(null,"FFF3CA",sign,.005f,0,.07f,.01f,1.7f));
   marks.Add(Box(null,i%2==0?"FF623D":"FFE8BF",sign*3.25f,.06f,0,.35f,.14f,3));
  }
  Athlete();
  for(int i=0;i<5;i++){
   var r=new Row();rows.Add(r);
   for(int j=0;j<3;j++)r.gates[j]=Joint(null,0,0);
   for(int j=0;j<5;j++){
    var bottle=Joint(null,0,0);r.bottles[j]=bottle;
    Limb(Joint(bottle,0,.3f),"16D6FA",.55f,.27f);
    Box(bottle,"FFFFFF",0,.03f,0,.28f,.14f,.28f);
    Box(bottle,"1974EB",0,.36f,0,.16f,.11f,.16f);
   }
  }
  Restart();running=false;bed.Stop();
 }
 void Restart(){
  metres=phase=air=slide=crash=glow=0;water=lane=0;region=-1;hero.position=Vector3.zero;
  running=true;paused=false;Change();for(int i=0;i<rows.Count;i++)Place(rows[i],30+i*23);
 }
 void Change(){
  region=(int)(metres/1000)%5;
  cam.backgroundColor=RenderSettings.fogColor=Col(skies[region]);
  ground.GetComponent<Renderer>().material.color=Col(earth[region]);
  bed.clip=clips[region];bed.Play();
  foreach(var tr in sides)Destroy(tr.gameObject);sides.Clear();
  for(int i=0;i<60;i++){
   int sign=i%2==0?-1:1;
   var tr=Joint(null,sign*(4.8f+(i*17%7)*.65f),0);sides.Add(tr);
   float h=3+i%6;
   if(region==4||region==0&&sign>0){
    Box(tr,region==4?"252042":"FFE0AD",0,h/2,0,2.6f,h,3);
    for(int j=1;j<h;j++)Box(tr,region==4?(j%2==0?"FF3988":"42EAFF"):"286883",0,j,-1.51f,1.9f,.42f,.05f);
   }else if(region==2){
    Shape(tr,PrimitiveType.Sphere,"C45E38",Vector3.zero,new Vector3(3,h*1.6f,4));
   }else{
    Box(tr,"734631",0,h*.3f,0,.27f,h*.6f,.27f);
    for(int j=0;j<3;j++)Shape(tr,PrimitiveType.Sphere,region==3&&j>0?"FFFFFF":region==0?"69B641":"216547",new Vector3(0,h*.55f+j*.68f,0),Vector3.one*(2.5f-j*.55f));
   }
  }
 }
 void Place(Row r,float z){
  r.z=z;r.free=z==30?1:Random.Range(0,3);
  int area=(int)(z/1000)%5;
  for(int i=0;i<3;i++){
   var gate=r.gates[i];gate.gameObject.SetActive(i!=r.free);
   foreach(Transform child in gate)Destroy(child.gameObject);
   int k=r.kind[i]=Random.Range(0,3);
   string c=new[]{"C78146","785037","C3542B","80C7EF","DE275D"}[area];
   float y=k==0?.35f:k==1?1.52f:1.3f;
   Box(gate,c,0,y,0,1.72f,k==2?2.6f:.7f,.55f);
   if(k==1)foreach(int sign in new[]{-1,1})Box(gate,c,.81f*sign,.7f,0,.13f,1.4f,.55f);
   foreach(int sign in new[]{-1,1})Box(gate,k==2?"FF2412":"FFF392",k==2?0:sign*.19f,y,-.29f,k==2?1.18f:.54f,.13f,.05f).localRotation=Quaternion.Euler(0,0,sign*(k==0?-35:35));
  }
  foreach(var b in r.bottles)b.gameObject.SetActive(true);
 }
 void Move(Vector2 v){
  if(Mathf.Abs(v.x)>Mathf.Abs(v.y))lane=Mathf.Clamp(lane+(v.x>0?1:-1),-1,1);
  else if(v.y>0&&air<=0){air=.76f;slide=0;}
  else if(v.y<0){slide=.65f;air=0;}
 }
 void OnApplicationPause(bool lost){if(lost&&running){paused=true;bed.Pause();}}
 void Update(){
  if(!running||paused)return;
  float dt=Mathf.Min(.05f,Time.deltaTime);
  if(crash>0){
   crash+=dt;hero.rotation=Quaternion.Euler(0,0,Mathf.Min(87,crash*165));
   if(crash>1){running=false;PlayerPrefs.SetInt("best",Mathf.Max((int)metres,PlayerPrefs.GetInt("best")));}return;
  }
  if(Input.GetMouseButtonDown(0))down=Input.mousePosition;
  Vector2 delta=(Vector2)Input.mousePosition-down;
  if(Input.GetMouseButtonUp(0)&&delta.magnitude>Screen.width*.04f)Move(delta);
  if(Input.GetKeyDown(KeyCode.LeftArrow))Move(Vector2.left);
  if(Input.GetKeyDown(KeyCode.RightArrow))Move(Vector2.right);
  if(Input.GetKeyDown(KeyCode.UpArrow))Move(Vector2.up);
  if(Input.GetKeyDown(KeyCode.DownArrow))Move(Vector2.down);
  float prev=metres;metres+=dt*Mathf.Min(24,11+metres*.022f);
  if(region!=(int)(metres/1000)%5)Change();
  air=Mathf.Max(0,air-dt);slide=Mathf.Max(0,slide-dt);glow=Mathf.Max(0,glow-dt);
  float x=Mathf.MoveTowards(hero.position.x,lane*2,dt*14),y=6.3f*air*(.76f-air)/.5776f;
  float before=phase;phase+=dt*Mathf.Min(14,10+metres*.006f);
  if(air==0&&slide==0&&(int)(before/Mathf.PI)!=(int)(phase/Mathf.PI))fx.PlayOneShot(clips[Mathf.Sin(phase)>0?5:7],.5f);
  hero.position=new Vector3(x,(slide>0?.38f:y)+.04f*Mathf.Abs(Mathf.Sin(phase)),0);
  hero.rotation=Quaternion.Euler(slide>0?-63:6,0,(x-2*lane)*6);
  for(int i=0;i<2;i++){
   float a=Mathf.Sin(phase)*(i==0?1:-1);
   thighs[i].localRotation=Quaternion.Euler(slide>0?-28:air>0?-63+i*50:a*43-14,0,0);
   calves[i].localRotation=Quaternion.Euler(slide>0?15:35+32*a,0,0);
   arms[i].localRotation=Quaternion.Euler(-a*41+18,0,0);
  }
  cam.transform.position=new Vector3(x*.48f,3.1f+y*.2f,-Mathf.Max(5.6f,3.2f/cam.aspect));
  cam.transform.rotation=Quaternion.Euler(11,0,0);
  cam.fieldOfView=61+Mathf.Min(6,metres*.01f);
  for(int i=0;i<marks.Count;i++){var t=marks[i];t.position=new Vector3(t.position.x,t.position.y,Mathf.Repeat((i/4)*3-metres,96)-10);}
  for(int i=0;i<sides.Count;i++){var t=sides[i];t.position=new Vector3(t.position.x,0,Mathf.Repeat(i*1.6f-metres,96)-10);}
  foreach(var r in rows){
   if(r.z<metres-10)Place(r,r.z+115);
   float z=r.z-metres;
   for(int i=0;i<3;i++){
    r.gates[i].position=new Vector3((i-1)*2,0,z);
    if(i==r.free||prev>=r.z||z>0||Mathf.Abs(x-(i-1)*2)>1)continue;
    if(r.kind[i]==0&&y>.65f||r.kind[i]==1&&slide>0)continue;
    crash=.01f;bed.Stop();fx.PlayOneShot(clips[6]);return;
   }
   for(int i=0;i<5;i++){
    var b=r.bottles[i];b.position=new Vector3(2*(r.free-1),.8f+.1f*Mathf.Sin(phase*.5f+i),z-3*i-3);
    b.Rotate(0,120*dt,0);
    if(b.gameObject.activeSelf&&Mathf.Abs(b.position.z)<.5f&&Mathf.Abs(x-b.position.x)<1){water++;glow=.16f;b.gameObject.SetActive(false);}
   }
  }
 }
 void OnGUI(){
  float w=Screen.width,h=Screen.height;
  var label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,fontSize=(int)Mathf.Min(w*.046f,h*.045f)};
  label.normal.textColor=Color.white;
  var btn=new GUIStyle(GUI.skin.button){fontSize=label.fontSize,fontStyle=FontStyle.Bold};
  if(!running||paused){
   GUI.DrawTexture(new Rect(0,0,w,h),cover,ScaleMode.ScaleAndCrop);
   GUI.color=new Color(.02f,.07f,.14f,.72f);GUI.DrawTexture(new Rect(0,h*.72f,w,h*.28f),Texture2D.whiteTexture);GUI.color=Color.white;
   GUI.Label(new Rect(0,h*.72f,w,h*.07f),((int)metres)+" m    /    BEST "+PlayerPrefs.GetInt("best")+" m",label);
   GUI.backgroundColor=new Color(1,.68f,.12f);
   if(GUI.Button(new Rect(w*.18f,h*.8f,w*.64f,h*.09f),paused?"RESUME":crash>0?"RUN AGAIN":"START RUN",btn)){
    if(paused){paused=false;bed.UnPause();}else Restart();
   }
   GUI.Label(new Rect(0,h*.9f,w,h*.06f),"Swipe or use arrow keys",label);
   label.fontSize=(int)Mathf.Min(w*.13f,h*.12f);
   GUI.Label(new Rect(0,h*.06f,w,h*.16f),"COAST RUSH",label);return;
  }
  GUI.color=new Color(.02f,.07f,.14f,.75f);GUI.DrawTexture(new Rect(0,0,w,h*.13f),Texture2D.whiteTexture);GUI.color=Color.white;
  GUI.Label(new Rect(0,h*.04f,w*.65f,h*.08f),(int)metres+" m    /    WATER "+water,label);
  if(GUI.Button(new Rect(w*.67f,h*.05f,w*.14f,h*.06f),AudioListener.pause?"OFF":"SFX",btn))AudioListener.pause=!AudioListener.pause;
  if(GUI.Button(new Rect(w*.83f,h*.05f,w*.14f,h*.06f),"II",btn)&&crash==0){paused=true;bed.Pause();}
  GUI.Label(new Rect(0,h*.89f,w,h*.08f),names[region],label);
  GUI.color=crash>0?Color.red:Color.cyan;GUI.DrawTexture(new Rect(0,h*.97f,w*(metres%1000)/1000,h*.008f),Texture2D.whiteTexture);
  GUI.color=new Color(crash>0?1:0,0,crash>0?0:1,crash>0?Mathf.Max(0,.38f-crash):glow*.45f);
  GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
 }
}
