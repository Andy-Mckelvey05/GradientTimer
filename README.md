# Gradient Timer

A simple Windows Forms timer that counts down from a time you set and changes colour as time passes.

## Features

- Countdown length is set in `timer.txt` (defaults to 10 minutes if the file is missing)
- Starts green and gradually changes to red
- Click the timer to pause/resume
- Plays `alarm.wav` when the timer finishes

## Setting the time

Edit `timer.txt` next to the exe:

```
min = 10
sec = 0
```

Restart the app to pick up the new time. There's no need to rebuild.

## Requirements

- .NET / C#
- Windows Forms
- `alarm.wav` in the application's working directory
- `timer.txt` next to the exe