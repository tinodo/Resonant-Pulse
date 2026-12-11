# Resonant Pulse 1.0.1

Resonant Pulse is a native Windows metronome and rhythm workstation (WinUI 3, .NET 10) for focused practice. It works on your own
computer: no account, no microphone, no network and no telemetry. It is free and open source (MIT).

## What you can do with it

- **Play** is the metronome. Type an exact tempo, or nudge it with the -, **TAP** and + buttons; switch on **Tap to start** and tap
  the beat to start at your own tempo. Choose a time signature from a sheet-music picker (or build your own), click the beat bars to
  change how strong each click is, add a count-in, a subdivision or swing, pick a sound, and set a practice timer in seconds, beats or
  bars. Most changes are heard while it plays.
- **Studio** is where you build your own rhythm in lanes: layers of clicks, each with its own pattern, sound, volume, pan and chance,
  with a Euclidean rhythm generator. A practice program is a list of steps with tempo ramps, repeats, silent bars and a time signature
  of their own, and it can repeat until you press Stop. A strip at the top shows the metronome while you edit. A change made in Studio
  is saved at once and heard after Stop, then Start.
- **Train** follows a program (status, progress and a chart of the planned tempo) and runs a keyboard timing check, whose result you
  can export as a CSV file.
- **Stage** is a setlist for the stand: now playing, up next, Next with a count-in, notes for each song, Lock editing and Always on top.
- **Library** keeps your projects, starts you from ready-made rhythms, and exports WAV, MIDI, or one WAV per track in a ZIP.
- **Settings** has the language (English, Dutch, German, French and Spanish), the theme and Reduce motion. The audio output is chosen
  with **Audio** in the bar at the bottom.

Everything stays on your computer. Projects are ordinary files that you can save, open and share.

## What's new since 1.0.0

1.0.1 repairs what a code review of 1.0.0 found. It adds no feature.

- **Exported MIDI files no longer carry your setlist.** A MIDI file keeps the settings of the project as text, so that you can see where
  it came from. In 1.0.0 that text held the whole project, including every song of the setlist and its notes, which would travel with a
  file that you share. It now holds the project without its setlist, and the question before the export says so.
- **Save and export include what you just typed.** A value that you type in a field is applied when the field loses the keyboard focus,
  and a tempo is stepped a moment later. Save, Save to library and every export (WAV, MIDI, separate tracks) now wait for both, and for
  the edits that are queued, before they copy the project. Ctrl+S inside the Project panel saves the name typed there, and the focus
  goes back to the field that you were typing in.
- **A rhythm that cannot be looped is refused when you make the change.** When the layers and the silent bars only line up again after
  more than 4096 bars, the rhythm cannot loop, and Start refused it with an error. The change is now refused as you make it, with the
  same explanation, and the next song of a setlist is checked before the song that plays is stopped. A project that is over the limit
  already (opened from a file) stays editable, so that it can be repaired.
- **Exporting a WAV asks before it replaces its manifest.** A WAV is written together with `name.wav.manifest.json`, the file that records
  how it was made. The save dialog only asks about the WAV, so the page now asks before it replaces a manifest that the dialog did not
  ask about. Declining removes the empty file that the dialog made for a new name.
- **The volume slider follows the lock, and a drag is one step of Undo.** While the project is locked (Stage, *Lock editing*) the volume
  slider in the audio options is off. It used to change what you heard and then be refused, so the volume came back at the next Undo,
  Open or song. A drag of the slider is now one step of Undo, one check and one write instead of one for each tick, so one drag can no
  longer push the whole Undo history (64 steps) out.
- **Less work, and a log that stays small.** Start compiles the two plans of a rhythm side by side. A rename, a song note, the order of
  the setlist and the volume are checked without compiling the rhythm again. The section that a position falls in is found by a binary
  search. A large library is read several files at a time, an unchanged file is not read again the second time, and Search waits for a
  pause once the library holds 50 projects. The log file (`app.log`) moves aside as `app.log.1` at 1 MiB, so it cannot grow without end.
  Apart from the second look at a library, which a unit test counts, the gain was not timed again after the change.

## Install and requirements

- Windows 11 24H2 (build 26100) or later, on x64 or ARM64.
- Download the ZIP for your architecture from this page, extract **all** files, and run `ResonantPulse.exe`. The ZIP includes the .NET
  and WinUI runtime files. A `.sha256` file accompanies each ZIP.
- The ZIPs are not signed, so Windows SmartScreen may warn. Compare the SHA-256 checksum instead of turning protection off.
- Microsoft Store: since 4 November 2026 (the release date in the Store's catalog; added to these notes on 5 November) Resonant Pulse is in
  the [Microsoft Store](https://apps.microsoft.com/detail/9nrfh2c8x2ql): free, one click to install, kept up to date by the Store. A new
  version reaches the Store only after Microsoft has certified it, so the Store can be behind the download on this page.

## Known limits

- **Sound and timing were not measured on other hardware.** No hosted runner has an audio output, and the automatic checks play at an
  inaudible volume. 1.0.0 was listened to on the owner's PC; 1.0.1 changes no sound and was not listened to again. No listening or
  timing test was made on other hardware, and nothing here is a claim of microsecond timing.
- **Not tried by hand:** typing a value and then pressing Save or Ctrl+S, the volume slider (one drag, one step of Undo) and its lock, and
  the question about a manifest, with Cancel, in the real Windows save dialog. Unit tests cover their parts, and the automatic first-use
  check on a hosted runner shows that the commands still work, but no test drives the window through those steps.
- **Not tried:** Narrator, the Contrast themes, Windows text sizes above 100%, ARM64 hardware, and an install of the Store package on a
  clean Windows.
- **Translations:** the Dutch, German, French and Spanish texts have not been read by a native speaker.
- **Files:** the Windows save and open dialogs were exercised by a stand-in in the automatic checks (they cannot open on a build
  runner), and nobody has opened a tracks ZIP in music software. A long export (WAV, MIDI or CSV) shows no notice while it writes.
- **Known and not fixed:** after *Save to library* the list above the button gets a row, which can push the button out of view in a
  narrow window, and the page does not follow it. Studio has no Help panel of its own and no button that stops and starts for you.

The notes of 1.0.0 are in
[docs/RELEASE-NOTES-1.0.0.md](https://github.com/tinodo/Resonant-Pulse/blob/main/docs/RELEASE-NOTES-1.0.0.md), and those of the earlier previews, with
their known issues, in
[docs/RELEASE-NOTES-previews.md](https://github.com/tinodo/Resonant-Pulse/blob/main/docs/RELEASE-NOTES-previews.md). What is built and
what is not is in [docs/CAPABILITIES.md](https://github.com/tinodo/Resonant-Pulse/blob/main/docs/CAPABILITIES.md), the evidence is in
[docs/DELIVERY.md](https://github.com/tinodo/Resonant-Pulse/blob/main/docs/DELIVERY.md), and the privacy policy is
[docs/PRIVACY.md](https://github.com/tinodo/Resonant-Pulse/blob/main/docs/PRIVACY.md).
