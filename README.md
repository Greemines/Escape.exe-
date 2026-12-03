# Escape.exe: The Cyber Vault

> Trapped inside a locked cyber vault. Crack the codes, beat the clock, find the exit.

A programming puzzle escape game built in **C# Windows Forms** for the **Visual Programming** semester project (BSE 5A, Bahria University).

## Team CodeBreakers

| Member | Registration No. |
|---|---|
| Minahil Chaudhry | 09-131242-045 |
| Javeria Lodhi | 09-131242-033 |

**Submitted to:** Miss Raheela Ambrin

## Responsibilities

### Minahil Chaudhry
- **Room 2: Missing Keyword** (Easy)
- **Room 4: Logic Gate Switches** (Hard)
- **Final Room:** exit-code lock puzzle
- **GameSession:** shared countdown timer that keeps running across all rooms
- **PuzzleBank:** question banks for Rooms 2 and 4, exit code and lock-clue generator
- **Scoring, Leaderboard & JSON storage** (`scores.json`)

### Javeria Lodhi
- **Room 1: Binary Door** (Easy)
- **Room 3: Caesar Cipher** (Medium)
- **Room 5: Algorithm Trace** (Hard)
- **Start screen** with boot-up intro, name and email validation, and navigation between forms
- **PuzzleBank:** question generators for Rooms 1, 3 and 5
- **Hint system & wrong-answer penalty**
- **Result screen** (Escaped / Game Over / New Best)
- **Polish:** neon popups, sound effects, progress map, timer alarm, medal leaderboard, best score per player

### Shared by both
Visual theme, input validation, GitHub, testing and bug fixing, final report and project demonstration.

## About the Game

The player is trapped inside a locked cyber vault and must clear five security rooms before a **10-minute** countdown reaches zero. Each room is protected by a computing challenge that gets harder as you go. Solving a room unlocks the next one and reveals one digit of the exit code, but **not its position**. In the Final Room, the player uses lock clues to work out the right order. Each player's best score is saved to a local leaderboard.

## The Rooms

| Room | Challenge | Difficulty | How the player answers |
|---|---|---|---|
| R1 | **Binary Door:** convert a 4-bit binary number to decimal | Easy | TextBox + Submit |
| R2 | **Missing Keyword:** choose the C# keyword that completes a line of code | Easy | ComboBox with 4 options |
| R3 | **Caesar Cipher:** decode a word shifted 1 to 5 places | Medium | TextBox |
| R4 | **Logic Gate Switches:** set 4 switches so all 3 lamps turn green | Hard | 4 CheckBoxes, lamps change colour |
| R5 | **Algorithm Trace:** write the array after one pass of bubble sort | Hard | TextBox |
| Final | **Exit Code Lock:** use the lock clues to put the 5 found digits in the right order | Hard | TextBox, no hints allowed |

### The Final Room lock puzzle

Each room gives one digit, in a random order. The Final Room shows the found digits and 3 to 5 lock clues, for example:

    7 1 4 9 2  ->  One digit is in its right place
    2 9 7 4 1  ->  No digit is in its right place

The clues are generated fresh every game, and the program checks every possible order (5! = 120) so that **exactly one** answer fits all the clues.

## Features

**Core (from the proposal)**
- Player name entry with validation
- 10-minute countdown with a draining ProgressBar that continues across rooms
- 3 hints per game (−50 points each, not allowed in the Final Room)
- Wrong-answer penalty: every 3 wrong answers in a room cost 30 seconds
- Random puzzle versions from question banks and code generators
- Score and Result screen (Escaped / Game Over)
- Top 10 leaderboard saved to `scores.json`
- Input validation on every screen

**Polish & extras**
- Terminal-style **boot-up intro** that types itself out on the Start screen
- **Email-based player identity** with format validation (Regex); each player keeps only their **best score**
- **★ NEW BEST!** on the Result screen when a player beats their record
- Custom **neon popups** instead of standard message boxes
- **Sound effects** generated in code (correct, wrong, hint, penalty, alarm, escape, game over)
- **Progress map** in every room: `R1 > R2 > [R3] > R4 > R5 > EXIT`
- **Timer alarm:** the clock blinks red in the last 60 seconds, with alarms at 1:00 and 0:10
- **Medal leaderboard:** gold, silver and bronze for the top 3

## Scoring

score = (rooms solved × 200) + seconds remaining − (hints used × 50)

Each player keeps their best score. Ties on the leaderboard are broken by the faster time.

## Changes from the Proposal

- **Timer reduced from 15 to 10 minutes** after play-testing showed 15 minutes was too long.
- **Final Room upgraded to a lock-clue puzzle.** In the original design the found digits were shown in order, which made the Final Room too easy. Each room still gives one digit and the exit code is still 5 digits, but the player now has to work out the order from the clues.
- **Email added to the Start screen** so that each player appears on the leaderboard only once, with their best score. The game stays fully offline.
- **Optional extras from the proposal's "if time permits" list** were added: sound effects and visual polish.

## Built With

- **Language:** C#
- **Framework:** .NET 10 · Windows Forms
- **IDE:** Visual Studio Community 2026
- **Storage:** Local JSON file (`System.Text.Json`)
- **Version control:** Git & GitHub

## How to Run

1. Install **Visual Studio 2026** with the **.NET desktop development** workload.
2. Clone this repository:
   git clone https://github.com/Greemines/Escape.exe-.git
3. Open `EscapeExe.slnx` in Visual Studio.
4. Press **F5** to build and run.

## Project Proposal

The full proposal is included in this repository: `Escape. exe Project Proposal.pdf`
