# Cartomancy

An offline Windows 11 reference for readers using a physical deck of 52 playing cards.

## Installation

Open [Windows builds](https://github.com/f-ritz/cartomancy/actions/workflows/windows.yml), select a successful run and download **Cartomancy-Windows** under Artifacts. Extract the ZIP and run **Cartomancy-Setup.exe**. The installer is unsigned and installs for the current Windows user.

## Encyclopedia

Select a suit or search by name, keyword or shorthand such as `7D`, `7♦` or `Seven of Diamonds`. Select a card to see its meaning. All 52 entries include full definitions. Twelve cards include extended commentary. Open **Reference guide** for suit, number and court card notes.

## Manual spread

Draw from your physical deck and select each matching card in sequence. Green backgrounds indicate cards already placed. Select a card in the spread to inspect it, move it earlier or later, or remove it. Switching to the encyclopedia preserves the spread. Closing the app clears it.

All draws and interpretations are yours. The program uses no network services.

## Building

On Windows 11 with .NET Framework 4.8 and Inno Setup 6 installed in its default location, run `./build.ps1` from PowerShell. The script compiles the WPF application, checks the deck, search and spread operations, then writes the installer to `Output`.

The deck in `cards.txt` contains entries separated by a line containing `===`, ace through king in hearts, diamonds, clubs and spades order.
