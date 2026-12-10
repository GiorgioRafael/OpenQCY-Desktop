# TODO

## Device settings: show what the device has, edit only on request

Goal: the app must never surprise the user or the earbuds.

- [x] On connect, show the earbud's **actual current settings** exactly as read from the device (device is the source of truth). (via `RefreshAsync`/`ApplyDeviceState`; profile is applied only if user opted in and then only non–link-restarting in auto path)
- [x] Let the user edit any setting manually afterwards. (UI controls write/save locally; changes sent only when user runs Apply/profile apply actions)
- [x] Do **not** auto-load/auto-apply the saved profile on connect. (Done: `AutoApplyEnabled` defaults to off and profiles < v5 are migrated off.)
- [x] Apply settings only on an explicit "Apply" action. (auto path skips link-restarting; full apply is explicit button; live toggles still send immediately — note this is the current behavior)
- [x] Never send link-restarting settings (LDAC, multipoint) automatically; only on explicit apply. (Done for the automatic path.)
- [ ] Make sure an accepted setting can never put the N60 into a reboot loop. (mitigated: auto apply off + skip LDAC/multipoint on auto; still possible if user explicitly applies a bad combo — needs device-side validation/hardware testing)
