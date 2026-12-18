# Cricket 3D · Match Day v1

## Satu ke Mac par

1. GitHub Desktop mein Fetch origin karo aur **feature/cricket-match-v1** select karo. Agar local edits hain toh pehle save/commit karo. Is branch mein Unity 6.3 integration branch ka project included hai.
2. Unity Hub mein repo ke andar **Cricket-3D-Starter** folder open karo. Version baseline 6000.3.0f1 hai. Package restore aur compilation finish hone do. Red Console error aaye toh pehla error capture karo.
3. **Tools > Cricket 3D > Test Match Scoring** chalao. Console mein success check karo.
4. **Tools > Cricket 3D > Create Match Day** se nayi scene save hogi. Iske liye Build Prototype chalane ki zarurat nahi. Scene mein Play dabao. Ground aur characters Play par generate hote hain.
5. Android Build Support (SDK, NDK, JDK) available ho toh File > Build Profiles mein Android par switch karo. Phone landscape mein test karo. **Tools > Cricket 3D > Build Match Day APK** ek development APK banata hai, sirf active match scene include karta hai. Output Assets folder ke bahar rakho. APK GitHub par commit mat karo.
6. Scene, import metadata aur package lock ko review karke branch mein commit karo. Generated Library, Temp, Logs, credentials aur signing keys exclude karo.

## How to play

- Practice • six legal deliveries. Select direction from the batter's viewpoint, Ground or Loft, Send Ball, then tap Shot as the white bar enters green. For a shot inside the boundary tap Run once per attempted run. A late attempt can cost a wicket. Nets are visual side guides, field rules still apply.
- Quick match • select 2, 5, 10 or 20 overs, choose to bat or bowl first, set AI difficulty and start. New Match replaces the single offline save. Home mid-delivery rolls back to the last completed delivery. Practice leaves your match save intact.
- Bowling • pick line, length and type. Tap Bowl before the meter enters red. The CPU handles its own shots and running. Fielders automatically retrieve the ball.
- Review • watch the ball path in slow motion, continue or open the scorecard. Replay tracks the ball only. Player animations are provisional.
- Offline arcade scoring • six legal deliveries per over, odd-run and over strike changes, extras, free hit, bowled, caught, simplified striker run-out, boundaries, ten wickets, chase and tie. No LBW, complex crossing, byes, leg byes, stumping, complete dismissal rules, individual statistics or bowler restrictions yet. Match Day has its own discrete 120 Hz ball simulation. Physics V1 remains available in its test scene. Neither simulation is calibrated against match data.

## Optional two-player room test

Run `node tools/room-server.mjs` from the repo root with Node 22+ on a development computer. No npm install. Local address is http://127.0.0.1:8787/room. Use the Editor and a second local client on the same machine if local HTTP is available under your development policy. For phones use a trusted HTTPS development endpoint pointing at that server and assign Room URL on Match Day before building. Loopback on a phone means the phone itself. Keep production security settings enabled.

Create a room, share the 8-character invitation privately, join from the second client. Each side locks one line and one action per turn. Matching line gives the batter a chance at a boundary. Block counters Swing, Drive counters Spin and Loft counters Pace. A bats first and B chases. Six turns per innings, with early chase. This is a separate tactical mini-game with server-resolved moves, no live physics synchronization. Leaving loses the token. Rooms expire after 15 minutes of inactivity on the next request or on server restart. No public deployment, accounts, matchmaking, persistent rankings or production abuse protection. Use in private development only.

## Verification

Run `node tools/verify-match.mjs` for HTTP room tests and a projection of the integer Score rules to JavaScript. This does not compile Unity code. Run the Unity scoring menu separately.

Manual acceptance checks for Unity 6.3
- Verify one broadcast camera, no duplicate old demo, stadium orientation, ball visibility and bat grip. The builder looks up the existing LOD1 stadium section, bat and red ball by filename. If a prefab is unavailable there is a primitive fallback. Players are temporary procedural stand-ins. Check shader stripping in the player.
- Test a dot, boundary, wide, protected free hit, run-out, innings switch, tie, early victory and restart. Check both user roles. Confirm pause freezes play, replay never scores twice, and loading a save returns to the correct innings.
- Test touch targets and safe area in landscape on a 6 GB and an 8 GB device. Record frame times, memory and thermals after sustained play. FPS selector is a cap request only. Record installed and compressed sizes separately.
- Confirm the original prototype and Physics Test still work without Match Day. No existing scenes were replaced. Built-in rendering and IMGUI are retained for this prototype. No URP conversion, Cinemachine, cloud provisioning or production assets are included.

## Engineering notes

The Match Day builder and development APK action are Editor-only. Added package references for audio, IMGUI, JSON and UnityWebRequest. The old runtime starter now skips Match Day and Physics Test. Preferences store local settings, best nets score, wins and the offline save. No analytics or external network request during offline play.

Design references reviewed: Unity craft-game-floors guidance on playable loop, character motion, game feel, placeholder assets, art direction, lighting, camera rigs, shell, audio and visual scorecard. Unity API references for EditorSceneManager.SaveScene and GUI.Button. Some version-specific docs could not be retrieved. No editor capture, before/after scorecard, native C# compile, Play Mode, package restore or Android build was possible in the authoring environment.
