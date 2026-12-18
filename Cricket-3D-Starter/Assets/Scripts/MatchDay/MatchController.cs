using System.Collections.Generic;
using UnityEngine;

namespace MatchDay
{
    public sealed partial class MatchController : MonoBehaviour
    {
        public GameObject stand, ballAsset, batAsset;
        public Camera view;
        enum Phase { Menu, Ready, Incoming, Outfield, Return, Review, Replay, Result, Rooms }
        Phase phase;
        Score score = new Score();
        bool practice, paused, sound, night, batFirst = true, batting, loft, hit, pitched, wide, fault;
        int level = 1, overs = 2, frameCap = 60, best, wins, previousCap;
        int aim, line, length = 1, style, bounceCount, runner, chosen, replayIndex;
        float elapsed, flight, impactTime, swingAt, spin, travel, runTime, returnTime, replayTime;
        float speed, quality;
        float ReleaseMeter => Mathf.PingPong(Time.time * .86f,1);
        string banner = "", feedback = "";
        Vector3 pos, velocity, throwFrom;
        readonly List<Vector3> path = new List<Vector3>(1500);
        const float Step = 1f/120, Radius = .036f, Boundary = 63f, Contact = 8.75f;
        const string Slot = "matchday.v1";
        float debt;
        bool HasSave => PlayerPrefs.HasKey(Slot);
        [System.Serializable] class Save
        {
            public Score score;
            public int level;
            public bool first;
        }

        void Start()
        {
            previousCap = Application.targetFrameRate;
            best = PlayerPrefs.GetInt("md.best");
            wins = PlayerPrefs.GetInt("md.wins");
            sound = PlayerPrefs.GetInt("md.sound",1) == 1;
            night = PlayerPrefs.GetInt("md.night") == 1;
            frameCap = PlayerPrefs.GetInt("md.fps",60);
            Application.targetFrameRate = frameCap;
            BuildGround();
            SetLight();
            Home();
        }
        void Home()
        {
            paused = false;
            phase = Phase.Menu;
            nets.SetActive(false);
            view.transform.position = new Vector3(10,8,21);
            view.transform.LookAt(Vector3.zero);
            ball.position = new Vector3(0,1.9f,-9);
            bat.localRotation = Quaternion.identity;
            marker.gameObject.SetActive(false);
            ResetPlayers();
        }
        void Begin(bool nets)
        {
            practice = nets;
            score = new Score { limit = nets ? 6 : overs * 6 };
            if (!nets) SaveProgress();
            Prepare();
        }
        void ResumeSave()
        {
            var data = JsonUtility.FromJson<Save>(PlayerPrefs.GetString(Slot));
            if (data == null || data.score == null || data.score.finished || data.score.limit <= 0)
            { PlayerPrefs.DeleteKey(Slot); return; }
            score = data.score;
            practice = false;
            batFirst = data.first;
            level = data.level;
            overs = score.limit/6;
            Prepare();
        }
        void SaveProgress()
        {
            if (practice) return;
            if (score.finished) PlayerPrefs.DeleteKey(Slot);
            else PlayerPrefs.SetString(Slot,JsonUtility.ToJson(new Save { score=score, level=level, first=batFirst }));
            PlayerPrefs.Save();
        }
        void Prepare()
        {
            batting = practice || (score.innings == 1) == batFirst;
            phase = Phase.Ready;
            elapsed = debt = 0;
            swingAt = -10;
            feedback = "";
            aim = 0;
            loft = false;
            ResetPlayers();
            ball.position = new Vector3(0,2,-9);
            nets.SetActive(practice);
            bat.localRotation = Quaternion.identity;
            SetCamera();
            marker.gameObject.SetActive(!batting);
        }
        float LengthZ => length == 0 ? -.5f : length == 1 ? 3.6f : 6.5f;
        void Launch()
        {
            if (batting)
            {
                length = Random.Range(0,3);
                style = Random.Range(0,3);
                line = Random.Range(-1,2);
            }
            speed = style == 2 ? 17 : style == 1 ? 23 : 28;
            spin = style == 2 ? -1.7f : style == 1 ? 1.8f : 0;
            float pitchTime = (LengthZ+9)/speed;
            float x = line*.32f;
            fault = batting ? (!practice && Random.value < .035f) : ReleaseMeter > .91f;
            pos = new Vector3(0,2,-9);
            velocity = new Vector3(x/pitchTime - .5f*spin*pitchTime,
                (Radius-2)/pitchTime + 4.905f*pitchTime,speed);
            impactTime = pitchTime + (Contact-LengthZ)/(speed*.84f);
            flight = elapsed = debt = travel = runTime = 0;
            hit = pitched = wide = false;
            bounceCount = runner = 0;
            path.Clear();
            path.Add(pos);
            marker.gameObject.SetActive(false);
            phase = Phase.Incoming;
            Cue(thud);
            if (!batting)
            {
                float error = .19f - .048f*level;
                swingAt = impactTime + Random.Range(-error,error);
                aim = Mathf.Clamp(line + (Random.value < .25f ? Random.Range(-1,2) : 0),-1,1);
                loft = Random.value < .42f;
            }
        }
        void Update()
        {
            if (phase == Phase.Rooms) { PollRoom(); return; }
            if (paused) return;
            if (phase == Phase.Ready && !batting) marker.position = new Vector3(line*.32f,.065f,LengthZ);
            if (phase == Phase.Replay)
            {
                replayTime += Time.deltaTime*.62f;
                replayIndex = Mathf.Min((int)(replayTime/Step),path.Count-1);
                ball.position = path[replayIndex];
                FollowBall();
                if (replayIndex == path.Count-1) phase = Phase.Review;
                return;
            }
            if (phase != Phase.Incoming && phase != Phase.Outfield && phase != Phase.Return) return;
            debt += Mathf.Min(.1f,Time.deltaTime);
            while (debt >= Step && (phase == Phase.Incoming || phase == Phase.Outfield || phase == Phase.Return))
            {
                debt -= Step;
                elapsed += Step;
                if (phase == Phase.Incoming) Incoming();
                else Field();
                path.Add(pos);
            }
            ball.position = pos;
            float arc = Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-swingAt+.085f)/.17f));
            if (swingAt > -1) bat.localRotation = Quaternion.Euler(115*arc,aim*35,0);
            AnimatePlayers();
            if (hit) FollowBall();
        }
        void Incoming()
        {
            float oldZ = pos.z;
            velocity.y -= 9.81f*Step;
            if (!pitched) velocity.x += spin*Step;
            pos += velocity*Step;
            if (pos.y <= Radius && velocity.y < 0)
            {
                pos.y = Radius;
                velocity.y *= -.56f;
                velocity.z *= .84f;
                if (!pitched) { velocity.x += style == 2 ? 1.55f : 0; Cue(thud); }
                pitched = true;
            }
            if (oldZ < Contact && pos.z >= Contact)
            {
                wide = Mathf.Abs(pos.x) > .84f;
                float diff = Mathf.Abs(swingAt-elapsed);
                float offset = Mathf.Abs(pos.x-aim*.38f);
                float window = batting ? .18f-.022f*level : .155f;
                quality = Mathf.Clamp01(1-diff/window);
                if (quality > 0 && offset < .51f && pos.y < 1.55f)
                {
                    hit = true;
                    wide = false;
                    float angle = (aim*48+(swingAt-elapsed)*110)*Mathf.Deg2Rad;
                    float elevation = (loft ? 36 : 6)*Mathf.Deg2Rad;
                    float power = (13+25*quality)*(1-.65f*offset);
                    velocity = new Vector3(Mathf.Sin(angle)*Mathf.Cos(elevation),Mathf.Sin(elevation),
                        -Mathf.Cos(angle)*Mathf.Cos(elevation))*power;
                    feedback = quality > .8f ? "Sweet spot" : quality > .45f ? "Good contact" : "Edge";
                    phase = Phase.Outfield;
                    chosen = -1;
                    Cue(crack);
                }
                else feedback = swingAt < -1 ? "Left alone" : (offset >= .51f ? "Wrong line" : "Miss");
            }
            if (!hit && pos.z >= 10.06f)
                Finish(0,Mathf.Abs(pos.x)<.15f && pos.y<.75f ? "Bowled" : "");
        }

        void Field()
        {
            flight += Step;
            if (phase == Phase.Return)
            {
                float fraction = (flight-returnTime)/(.36f + throwFrom.magnitude/28);
                pos = Vector3.Lerp(throwFrom,new Vector3(0,.55f,10),fraction)
                    + Vector3.up*(3*fraction*(1-fraction));
                if (fraction >= 1)
                {
                    int runs = Mathf.Min(3,(int)(runTime/2.9f));
                    Finish(runs,runner > runs ? "Run out" : "");
                    return;
                }
            }
            else
            {
                velocity -= velocity*(.009f*velocity.magnitude*Step);
                velocity.y -= 9.81f*Step;
                pos += velocity*Step;
                if (pos.y < Radius)
                {
                    pos.y = Radius;
                    bounceCount++;
                    if (velocity.y < -.8f) { velocity.y *= -.43f; velocity *= .86f; }
                    else { velocity.y = 0; velocity = Vector3.MoveTowards(velocity,Vector3.zero,3.6f*Step); }
                }
                travel = new Vector2(pos.x,pos.z).magnitude;
                if (travel >= Boundary) { Finish(bounceCount == 0 ? 6 : 4,""); return; }
                if (chosen < 0 || flight < .2f)
                {
                    float nearest = float.MaxValue;
                    var forecast = pos + new Vector3(velocity.x,0,velocity.z)*.85f;
                    for (int i=0;i<fielders.Length;i++)
                    {
                        float d = (fielders[i].position-forecast).sqrMagnitude;
                        if (d < nearest) { chosen = i; nearest = d; }
                    }
                }
                var f = fielders[chosen];
                var ground = new Vector3(pos.x,0,pos.z);
                f.position = Vector3.MoveTowards(f.position,ground,(6.5f+(batting ? level : 1))*Step);
                if (Vector3.Distance(f.position,ground)<1.05f && pos.y<2.1f)
                {
                    if (bounceCount == 0 && !score.free && !fault) { Finish(0,"Caught"); return; }
                    throwFrom = pos;
                    returnTime = flight;
                    phase = Phase.Return;
                }
                if (!batting && runner < 3 && travel > 12 + runner*19 && phase == Phase.Outfield)
                    runner++;
            }
            if (runner > 0)
            {
                runTime = Mathf.Min(runTime+Step,runner*2.9f);
                float z = Mathf.Lerp(8.8f,-8.8f,Mathf.PingPong(runTime/2.9f,1));
                batter.position = new Vector3(.65f,0,z);
                partner.position = new Vector3(-.8f,0,-z);
            }
        }
        void Finish(int runs,string wicket)
        {
            int before = score.innings;
            score.Add(runs,wide,fault,wicket);
            banner = score.last.Trim();
            if (before != score.innings && !practice) banner += "   /   Innings break";
            if (runs >= 4 || wicket != "") Cue(chime);
            if (practice && score.innings == 2)
            {
                best = Mathf.Max(best,score.first);
                PlayerPrefs.SetInt("md.best",best);
                PlayerPrefs.Save();
            }
            if (score.finished && Won()) { wins++; PlayerPrefs.SetInt("md.wins",wins); }
            SaveProgress();
            phase = Phase.Review;
        }
        bool Won() => batFirst ? score.first > score.runs : score.runs > score.first;
        bool Ended => score.finished || (practice && score.innings == 2);
    }
}
