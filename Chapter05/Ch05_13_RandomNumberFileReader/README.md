# Chapter 5, Problem 13: Random Number File Reader

**Book:** Gaddis, *Starting Out with Visual C#*, 6th edition, Chapter 5 Programming Problems, starts on page 338. Read the full problem in the book; this is a short summary.

## What it should do

Clicking Open opens an Open dialog to pick the file made by problem 12. Read the numbers into the ListBox, then show their total and how many numbers were read.

## Notes

`openFile` is an OpenFileDialog in the tray under the form in the Designer.

## Controls already on the form

I made up these control names. You can rename them in the Properties window if you want.

| Name | Type | What it's for |
|---|---|---|
| `lstNumbers` | ListBox | Shows the numbers from the file |
| `lblTotal` | Label (output) | Shows the total |
| `lblCount` | Label (output) | Shows how many numbers |
| `openFile` | OpenFileDialog | Lets the user pick the file |
| `btnOpen` | Button | Picks and reads the file |
| `btnExit` | Button | Closes the form |

## Event handlers already created (empty)

These are in `Form1.cs`, ready for your code:

- `btnOpen_Click`
- `btnExit_Click`

## Book sections this practises

- 5.1 The while Loop, 5.3 The for Loop
- 5.5 Using Files for Data Storage
- 5.6 The OpenFileDialog and SaveFileDialog Controls

## Where this comes back

Files come back in ITEC 145 (the files unit after arrays and lists), where you'll read and write lists of data.
