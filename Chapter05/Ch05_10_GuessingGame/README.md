# Chapter 5, Problem 10: Random Number Guessing Game

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 337. Read the full problem in the book; this is a short summary.

## What it should do

The program picks a random number from 1 to 100. The user types a guess and clicks Guess. Show "Too high, try again." or "Too low, try again." On a correct guess, congratulate the user and pick a new number. Optional: count the guesses and show the count when they win.

## Notes

`Form1_Load` is already hooked up so the first number can be picked when the form opens.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `txtGuess` | TextBox | Where the user types a guess |
| `lblResult` | Label (output) | Too high, too low, or correct |
| `lblGuessCount` | Label (output) | Optional: number of guesses |
| `btnGuess` | Button | Checks the guess |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `Form1_Load`: runs once when the form opens
- `btnGuess_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop
- 5.7 Random Numbers
- 5.8 The Load Event
- 4.7 TryParse

## Where this comes back

Keeping a value between clicks (a field declared at the top of the class) comes back in ITEC 145.
