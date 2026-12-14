# Cricket 3D — Master roadmap

**Product:** Android offline, semi-realistic 3D cricket simulator. Initial release prioritizes a reliable short-over match; full T20, ODI, Test, tournaments, extensive animations and extra stadium environments follow when core gameplay is stable.

**Owners:** Rahul — project decisions/assets/UI/testing; Satu — Unity integration/physics debugging/Android builds; ChatGPT — scripts/architecture/prompts/review support. ChatGPT cannot itself execute Unity on Satu's machine.

| # | Phase | Rahul | Satu | ChatGPT | Exit criteria |
|---|---|---|---|---|---|
| 1 | Foundation & repository | GitHub/access | Unity setup | Starter docs/scripts | Clean project open |
| 2 | Base GLB assets | Models/prompts | Import | Asset checks | GLBs render correctly |
| 3 | Stadium prototype | Visual QA | Scene automation | Editor automation | Scene saved and visible |
| 4 | Physics | Reference/testing | Colliders/Play testing | Model/calibration scripts | Repeatable believable bowling |
| 5 | Bowling | UI/control design | Integration | Bowling controller | Targeted legal deliveries |
| 6 | Batting | Shot references | Collision/animation | Timing/shot logic | Timing-sensitive shots |
| 7 | Players/equipment | Generate assets | Rig/import | Specifications | Rigged characters |
| 8 | Animation | Source/approve | Animator setup | State code | Synced batting and bowling |
| 9 | Running | UX | Movement | Crease/run-out | Correct runs |
| 10 | Fielding | QA | Navigation | Field AI | Ball retrieval/catches |
| 11 | Opponent AI | Difficulty QA | Hook-up | AI logic | AI finishes a match |
| 12 | Rules/umpires | Cricket validation | Event integration | Rules engine | Supported rules pass tests |
| 13 | Match/scoring | HUD | Gameplay integration | Score state | Full short match |
| 14 | Modes/teams | Teams/design | Selectors | Tournament logic | Practice/Quick Match |
| 15 | Stadium polish | Remaining assets | Lighting/LOD | Placement tools | Mobile-ready arena |
| 16 | Mobile UI | Figma | UI and touch controls | Input/UI scripts | Touch playable |
| 17 | Audio/VFX | Licensed assets | Integrate | Event triggers | Correct effects |
| 18 | Save/settings | UX | Mobile save integration | Data logic | Progress persists |
| 19 | Optimization/QA | Device tests | Profiling/build | Fixes/test plans | Target phones stable |
| 20 | Release | Store assets | Signed build | Release checklist | Test-approved Android build |

## Milestones
- **V0.1**: Clean Unity project, imported models, physics prototype.
- **V0.2**: Bowling and batting controls, repeatable deliveries.
- **V0.3**: Short-over playable match with basic fielding and scoring.
- **V0.5**: Teams, menus, audio, optimized beta.
- **V1.0**: Reliable Android release.

**Time and budget:** Part-time initial release may take 10–18+ months; $0 extra development spending is a target, not a guarantee. Publishing fees and platform requirements are separate.

## Working rules
- New features go through a branch and PR.
- No claim of Unity compatibility without Satu's editor test.
- No direct changes to `main` by ChatGPT without an agreed review.
- Do not introduce missing dependencies without documenting install steps.
- Track bugs as GitHub issues with reproduction steps, Unity version, Console output, and device information.
