# Chapter 6, Problem 9: Rock, Paper, Scissors

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 6 Programming Problems, starts on page 389. Read the full problem in the book; this is a short summary.

## What it should do

Play Rock, Paper, Scissors against the computer. When the program starts, the computer secretly picks 1, 2 or 3 (rock, paper, scissors). The user clicks Rock, Paper or Scissors. Then show the computer's choice and the winner. If both chose the same, play again. Split the program into methods, one for each main job.

## Numbers you'll need

- Rock beats scissors
- Scissors beats paper
- Paper beats rock

## Methods the book asks for

You write these yourself. The names come from the book.

- Your choice of methods. The book only says each major task should be its own method.

## Notes

`Form1_Load` is hooked up for the computer's first pick. If you want pictures instead of buttons, they're on your PC in Documents > Student Sample Programs > Images > Rock Paper Scissors.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `btnRock` | Button | User picks rock |
| `btnPaper` | Button | User picks paper |
| `btnScissors` | Button | User picks scissors |
| `lblComputerChoice` | Label (output) | Shows the computer's choice |
| `lblResult` | Label (output) | Shows who won |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `Form1_Load`: runs once when the form opens
- `btnRock_Click`
- `btnPaper_Click`
- `btnScissors_Click`
- `btnExit_Click`

## Book sections this practises

- 6.2 void Methods
- 6.3 Passing Arguments to Methods, 6.5 Value-Returning Methods
- 5.7 Random Numbers
- 5.8 The Load Event
- 4.10 The switch Statement

## Where this comes back

Methods are the first topic of ITEC 145. Every program there is built from methods like this one.
