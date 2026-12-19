# Chapter 5, Problem 9: Addition Tutor

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 337. Read the full problem in the book; this is a short summary.

## What it should do

Shows an addition problem with two random numbers from 100 to 500, like "247 + 129 = ?". The user types an answer and clicks Check. Say whether it's right, then show a new problem.

## Notes

`Form1_Load` is already hooked up for you, since the first problem has to appear when the form opens (5.8 The Load Event).

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `lblProblem` | Label (output) | Shows the problem |
| `txtAnswer` | TextBox | Where the user types the answer |
| `lblResult` | Label (output) | Says right or wrong |
| `btnCheck` | Button | Checks the answer |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `Form1_Load`: runs once when the form opens
- `btnCheck_Click`
- `btnExit_Click`

## Book sections this practises

- 5.7 Random Numbers
- 5.8 The Load Event
- 4.7 TryParse

## Where this comes back

The Load event comes back in problem 10 and chapter 6 problem 9.
