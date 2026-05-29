# Implementation Notes

## Current Migration

- Removed the Harmony patch and deleted `Patches/AchievementHandlerBasePatch.cs`.
- Uses LabAPI player/server events for achievements, kills, damage, escapes, round start/end, and restarts.
- Uses Server-Specific Settings for the per-player MVP music toggle. Existing settings are preserved by merging and filtering only the configured MVP setting ID.
- MVP music uses reflection against `SecretLabNAudio.Core`. This keeps the plugin loadable when the audio plugin is absent and avoids compile-time package restore on ARM64.
- StatsSystem integration also uses reflection and writes `MVPs` only when the provider is available.
- Pocket Dimension deaths are credited by tracking `Scp106Events.TeleportedPlayer`; this avoids relying on the native PD teleporter's attackerless `UniversalDamageHandler`.
- The plugin now hard-references `SimpleHints.Api.dll` and uses low LabAPI load priority so SimpleHints can initialize first. It still sends round-end MVP output as broadcasts because that is a different game surface from transient hints.
- `treat_dummies_as_real_players_for_testing` is an explicit local harness switch. It lets LabAPI dummies pass MVP trackability and round-stat creation checks without changing the production default.

## Conflict Policy

- Broadcasts are sent only at round end.
- SSS registration removes only `Config.MvpMusicSettingId`.
- Audio playback is skipped cleanly when SecretLabNAudio is missing instead of preventing the plugin from loading.

## Open Questions

- Live verification is needed for SecretLabNAudio v2 extension-method reflection because compile-time references were intentionally removed.
