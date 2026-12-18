using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

namespace MatchDay
{
    public sealed partial class MatchController
    {
        [Tooltip("Use the same trusted HTTPS room server on both devices.")]
        public string roomUrl = "http://127.0.0.1:8787/room";
        [System.Serializable] class Move
        {
            public string op,code,key;
            public int lane,choice,turn;
        }
        [System.Serializable] class Room
        {
            public string code,key,last,error;
            public int seat,turn,a,b;
            public bool ready,locked;
        }
        Room room;
        string invite="", message="";
        bool waiting;
        int lane=1,choice=1,session;
        float poll;
        readonly string[] strokes = {"BLOCK","DRIVE","LOFT"};
        void OpenRooms()
        {
            phase=Phase.Rooms;
            room=null;
            message="";
            waiting=false;
            invite="";
            session++;
        }
        void PollRoom()
        {
            if(!waiting && room!=null && room.turn<12 && Time.unscaledTime>=poll)
                StartCoroutine(RequestRoom("status",session));
        }
        IEnumerator RequestRoom(string op,int ticket)
        {
            if(waiting) yield break;
            if(!roomUrl.StartsWith("https://") && !roomUrl.StartsWith("http://127.0.0.1:"))
            { message="Use HTTPS or the local test server."; yield break; }
            waiting=true;
            var move = new Move { op=op,code=room?.code ?? invite.Trim().ToUpperInvariant(),
                key=room?.key ?? "",turn=room?.turn ?? 0, lane=lane,choice=choice };
            using(var req=new UnityWebRequest(roomUrl,"POST"))
            {
                req.uploadHandler=new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(move)));
                req.downloadHandler=new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type","application/json");
                req.timeout=6;
                req.redirectLimit=0;
                yield return req.SendWebRequest();
                if(ticket!=session) yield break;
                waiting=false;
                poll=Time.unscaledTime+1.5f;
                message="Server unavailable. Check Room URL.";
                try
                {
                    var reply=JsonUtility.FromJson<Room>(req.downloadHandler.text);
                    if (reply!=null && !string.IsNullOrEmpty(reply.error)) message=reply.error;
                    else if(req.result==UnityWebRequest.Result.Success && reply!=null && !string.IsNullOrEmpty(reply.key))
                    { room=reply; message=""; }
                }
                catch(System.ArgumentException) { message="Invalid room response."; }
            }
        }
        void DrawRoom()
        {
            Panel(130,26,820,547,navy);
            Label(165,55,710,"PRIVATE ROOM   /   6 BALL DUEL",29,true);
            if(Button(770,48,136,"Back")) { session++; Home(); return; }
            if(room==null)
            {
                Label(165,135,730,"Two players choose a line and action. Highest score wins.",19);
                if(!waiting && Button(164,218,736,"Create room",true)) StartCoroutine(RequestRoom("create",session));
                invite=GUI.TextField(new Rect(165,318,342,54),invite,8);
                if(!waiting && Button(520,315,380,"Join with code")) StartCoroutine(RequestRoom("join",session));
                Label(165,405,740,"Requires a running Match Day room server.",18);
            }
            else
            {
                Label(165,126,754,"Code  "+room.code+"       A  "+room.a+"     B  "+room.b+"      You: "+(room.seat==0?"A":"B"),26);
                Label(165,188,754,room.last,20,true);
                if(room.turn>=12) Label(165,280,760, room.a==room.b?"Tie":(room.a>room.b)==(room.seat==0)?"You win":"Opponent wins",38);
                else if(room.ready)
                {
                    bool isBat=(room.turn<6)==(room.seat==0);
                    Label(165,238,754,(isBat?"BAT":"BOWL")+"   •   Ball "+(room.turn%6+1)+" / 6",22);
                    if(room.locked) Label(165,335,730,"Move locked. Waiting for opponent.",23);
                    else
                    {
                        lane=Row(165,306,sides,lane);
                        choice=Row(165,380,isBat?strokes:types,choice);
                        if(!waiting && Button(632,306,260,"Lock move",true,134)) StartCoroutine(RequestRoom("play",session));
                    }
                }
            }
            Label(165,480,745,message,20);
        }
    }
}
