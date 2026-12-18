using UnityEngine;

namespace MatchDay
{
    public sealed partial class MatchController
    {
        readonly string[] sides = {"LEFT","STRAIGHT","RIGHT"};
        readonly string[] lengths = {"SHORT","GOOD","FULL"};
        readonly string[] types = {"PACE","SWING","SPIN"};
        readonly string[] levels = {"Easy","Medium","Hard"};
        readonly int[] formats = { 2,5,10,20 };
        GUIStyle font;
        Color navy = new Color(.035f,.085f,.15f,.95f);
        Color mint = new Color(.48f,.97f,.77f);
        Color blue = new Color(.105f,.225f,.335f,.98f);
        void Panel(float x,float y,float w,float h,Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color = old;
        }
        void Label(float x,float y,float w,string text,int size=20,bool accent=false)
        {
            font.fontSize = size;
            font.normal.textColor = accent ? mint : Color.white;
            font.alignment = TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,w,size+16),text,font);
        }
        bool Button(float x,float y,float w,string text,bool primary=false,float h=60)
        {
            var rect = new Rect(x,y,w,h);
            bool clicked = GUI.Button(rect,GUIContent.none,GUIStyle.none);
            Panel(x,y,w,h,primary ? mint : blue);
            font.fontSize = 20;
            font.alignment = TextAnchor.MiddleCenter;
            font.normal.textColor = primary ? navy : Color.white;
            GUI.Label(rect,text,font);
            return clicked;
        }
        int Row(float x,float y,string[] options,int value)
        {
            for(int i=0;i<options.Length;i++)
                if(Button(x+i*145,y,140,options[i],i==value)) value=i;
            return value;
        }
        string Overs(int balls) => (balls/6)+"."+(balls%6);
        void OnGUI()
        {
            if (!view) return;
            if (font == null) font = new GUIStyle(GUI.skin.label) { fontStyle=FontStyle.Bold };
            var saved = GUI.matrix;
            var safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width/1080f,safe.height/600f);
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x-540*scale, Screen.height-safe.center.y-300*scale,0),
                Quaternion.identity,Vector3.one*scale);
            try { DrawScreen(); }
            finally { GUI.matrix=saved; }
        }
        void DrawScreen()
        {
            if (phase == Phase.Rooms) { DrawRoom(); return; }
            if (phase == Phase.Menu)
            {
                Panel(24,18,650,566,navy);
                Label(56,40,560,"CRICKET   /   3D",45);
                Label(58,107,590,"NETS BEST   "+best+"     •     MATCH WINS   "+wins,18,true);
                if(Button(56,162,273,"Practice  /  6 balls")) Begin(true);
                if(Button(345,162,296,"Private room")) OpenRooms();
                Label(56,244,550,"QUICK MATCH     /     OVERS",17,true);
                for(int i=0;i<4;i++)
                    if(Button(56+148*i,286,139,formats[i].ToString(),formats[i]==overs)) overs=formats[i];
                if(Button(56,365,273,batFirst?"Bat first":"Bowl first")) batFirst=!batFirst;
                if(Button(345,365,296,"AI   /   "+levels[level])) level=(level+1)%3;
                if(Button(56,450,585,HasSave ? "New match  •  replace saved match" : "Start match",true)) Begin(false);
                if(HasSave && Button(56,522,585,"Continue saved match",false,46)) ResumeSave();
                if(Button(810,373,240,sound ? "Sound on":"Sound off"))
                { sound=!sound; PlayerPrefs.SetInt("md.sound",sound?1:0); Cue(chime); }
                if(Button(810,440,240,night?"Night colours":"Day colours"))
                { night=!night; PlayerPrefs.SetInt("md.night",night?1:0); SetLight(); }
                if(Button(810,507,240,frameCap+" FPS target"))
                { frameCap=90-frameCap; Application.targetFrameRate=frameCap; PlayerPrefs.SetInt("md.fps",frameCap); }
                if(Event.current.type == EventType.Used) PlayerPrefs.Save();
                return;
            }
            if (paused)
            {
                Panel(289,150,502,290,navy);
                Label(321,176,428,"Paused",34);
                if(Button(320,260,438,"Continue",true)) paused=false;
                if(Button(320,339,438,"Home")) Home();
                return;
            }
            if (phase==Phase.Result)
            {
                Panel(242,82,596,436,navy);
                string title = practice ? "Nets complete" : score.first==score.runs ? "Match tied" :
                    Won() ? "You win" : "Opponent wins";
                Label(277,111,550,title,40,true);
                Label(277,197,550,(practice?"Nets":batFirst?"You":"CPU")+"     "+score.first+"/"+score.firstWickets+
                    "   ("+Overs(score.firstBalls)+")     Extras "+score.firstExtras,24);
                if(!practice) Label(277,252,550,(batFirst?"CPU":"You")+"     "+score.runs+"/"+score.wickets+
                    "   ("+Overs(score.balls)+")     Extras "+score.extras,24);
                else Label(277,252,550,"Personal best   "+best,24);
                if(Button(277,338,524,"Play again",true)) Begin(practice);
                if(Button(277,413,524,"Home")) Home();
                return;
            }

            bool netsEnd = practice && Ended;
            bool change = score.innings==2 && score.balls==0 && score.history=="" && phase==Phase.Review;
            Panel(16,12,402,112,navy);
            Label(32,19,375,(netsEnd?"NETS":change?"CHASE":batting?"BAT":"BOWL")+"    "+
                (netsEnd?score.first:score.runs)+"/"+(netsEnd?score.firstWickets:score.wickets)+"     "+
                Overs(netsEnd?score.firstBalls:score.balls)+" / "+score.limit/6,26);
            Label(32,63,370,score.innings==2 && !practice ?
                "Need "+Mathf.Max(0,score.first+1-score.runs)+" from "+(score.limit-score.balls)+" balls" :
                "Striker #"+score.striker+"    •    Extras "+(netsEnd?score.firstExtras:score.extras),18,true);
            if(score.free) Label(442,19,190,"FREE HIT",23,true);
            if(Button(918,12,146,"Pause")) { paused=true; return; }
            if(phase==Phase.Replay)
            {
                if(Button(815,510,240,"End replay")) { ball.position=pos; phase=Phase.Review; }
                return;
            }
            if(phase==Phase.Review)
            {
                Panel(16,389,1048,197,navy);
                Label(39,405,990,banner+"    "+feedback,30,true);
                Label(39,465,990,score.history,16);
                if(Button(40,512,306,"Ball replay")) { replayTime=0; SetCamera(); phase=Phase.Replay; }
                if(Button(700,512,337,Ended?"Scorecard":"Next delivery",true))
                { if(Ended) phase=Phase.Result; else Prepare(); }
                return;
            }
            if (phase==Phase.Ready && !batting)
            {
                Panel(15,350,514,235,navy);
                line = Row(55,367,sides,line+1)-1;
                length = Row(55,438,lengths,length);
                style = Row(55,509,types,style);
                Panel(626,379,430,103,navy);
                Label(645,389,390,"Release before red to avoid a no-ball",18);
                Panel(646,444,382,12,mint);
                Panel(994,444,34,12,Color.red);
                Panel(646+377*ReleaseMeter,437,5,26,Color.white);
                if(Button(803,495,245,"BOWL",true,78)) Launch();
            }
            else if ((phase==Phase.Ready || phase==Phase.Incoming) && batting)
            {
                aim = Row(20,510,sides,aim+1)-1;
                if(Button(480,510,199,loft?"LOFT":"GROUND",loft)) loft=!loft;
                Panel(16,440,666,53,navy);
                Label(30,446,646,"Choose a line. Tap SHOT as the marker reaches green.",19);
                if (phase==Phase.Ready)
                {
                    if(Button(766,469,286,"SEND BALL",true,101)) Launch();
                }
                else
                {
                    Panel(766,428,286,20,navy);
                    Panel(766+286*.73f,428,42,20,mint);
                    Panel(766+280*Mathf.Clamp01(elapsed/impactTime*.8f),423,5,30,Color.white);
                    if(Button(766,469,286,swingAt<0?"SHOT":"Played",true,101) && swingAt<0) swingAt=elapsed;
                }
            }
            else if(phase==Phase.Outfield || phase==Phase.Return)
            {
                Panel(18,490,425,81,navy);
                Label(35,506,390,Mathf.RoundToInt(travel)+" m radius   /   Runs "+(int)(runTime/2.9f)+" of "+runner,21);
                if(batting && runner<3 && Button(807,485,246,"RUN +1",true,85)) runner++;
            }
        }
    }
}
