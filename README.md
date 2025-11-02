# Console Calculator (C#)

A keyboard-only console calculator that supports adding, subtracting, multiplying, and dividing **multiple numbers at once**, formats results to **two decimals**, and includes a **10-slot memory**. Runs until the user quits.

## How to Run
```bash
dotnet build
dotnet run

## Features
- Add / Subtract / Multiply / Divide over multiple numbers
- Division-by-zero protection
- Two-decimal formatting
- 10-slot memory (store/recall/clear)
- Robust exception handling
- Keyboard-only console UI

## Project Summary
This project demonstrates designing and building a constrained **console application** using **object-oriented principles** in C#.  
The **AppController** manages user interaction and control flow, **InputParser** provides safe parsing, **CalcEngine** encapsulates arithmetic across variable-length inputs with explicit divide-by-zero handling, and **MemoryStore** gives users a 10-slot memory consistent with the spec.  
The application uses structured exception handling to keep the experience resilient and user-friendly, formats outputs to two decimals for readability, and runs continuously until the user quits.  
The repository includes a short demo video link showing the features in action.

## Demo Video
*(Paste your YouTube demo link here when ready)*
