# TODO

## Device settings: show what the device has, edit only on request

Goal: the app must never surprise the user or the earbuds.

- [ ] On connect, show the earbud's **actual current settings** exactly as read from the device (device is the source of truth).
- [ ] Let the user edit any setting manually afterwards.
- [ ] Do **not** auto-load/auto-apply the saved profile on connect. (Done: `AutoApplyEnabled` defaults to off and profiles < v5 are migrated off.)
- [ ] Apply settings only on an explicit "Apply" action.
- [ ] Never send link-restarting settings (LDAC, multipoint) automatically; only on explicit apply. (Done for the automatic path.)
- [ ] Make sure an accepted setting can never put the N60 into a reboot loop.
