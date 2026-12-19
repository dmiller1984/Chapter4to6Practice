# Chapter 5, Problem 8: Dice Simulator

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 337. Read the full problem in the book; this is a short summary.

## What it should do

Clicking Roll picks two random numbers from 1 to 6 and shows the matching die picture in each PictureBox.

## Notes

The die pictures are on your PC: Documents > Student Sample Programs > Chap05 > Die1.bmp to Die6.bmp. One way: add six hidden PictureBoxes holding the six pictures, or load them from the file. The book's tutorials in 5.7 show how.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `picDie1` | PictureBox | Shows the first die |
| `picDie2` | PictureBox | Shows the second die |
| `btnRoll` | Button | Rolls both dice |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnRoll_Click`
- `btnExit_Click`

## Book sections this practises

- 5.7 Random Numbers
- 4.10 The switch Statement

## Where this comes back

`Random` is used again in problems 9 and 10 and in chapter 6 problem 9 (Rock, Paper, Scissors).
