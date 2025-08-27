# D&D Point Buy Calculator

## Quick Start
**To run the application:** Extract and double-click the `.exe` file in `Point Buy.rar`

## Overview
This is a simple Point Buy calculator application for Dungeons & Dragons 5th Edition that I created very early in my programming development journey. It was built for fun, practice, and actual use in my D&D games to help create balanced character ability scores.

## Personal Note

This application represents one of my earliest forays into programming and game development tools. While the code may not reflect advanced programming practices, it was a valuable learning experience and has been genuinely useful in my D&D campaigns for creating balanced characters quickly and easily.

The project demonstrates my early interest in combining programming with my hobbies and creating practical tools that solve real problems I encountered as a player and Dungeon Master.

## Screenshots

### Standard Point Buy View
![Standard Point Buy](Screenshot%202025-08-27%20132330.png)
*The basic interface showing the standard D&D 5e point buy system with all ability scores and available points*

### Advanced Stats Visualizer
![Advanced Stats View](Screenshot%202025-08-27%20132409.png)
*The advanced view showing detailed breakdowns including adjustments, totals, modifiers, and racial bonuses*

## What This App Does

This Point Buy calculator helps D&D players create characters using the official point buy system from D&D 5th Edition. The app provides:

- **Standard Point Buy**: The core D&D 5e point buy system with 27 points to distribute
- **Frank's Method**: An alternative point buy variant
- **Interactive Controls**: Easy +/- buttons to adjust ability scores
- **Real-time Calculations**: Instant updates of remaining points and ability modifiers
- **Advanced Stats Visualizer**: Detailed breakdown showing:
  - Base ability scores
  - Racial and other adjustments
  - Final totals and modifiers
  - Point costs for each ability score
- **Randomize Function**: Generate random ability score arrays
- **Reset Function**: Quickly return to starting values

## The Codebase

This is a **Windows Presentation Foundation (WPF)** application built with **C#** and **.NET 6**. As one of my early programming projects, the codebase demonstrates:

### Project Structure
- **`PointsBuy.xaml`** - Main window UI layout and design
- **`PointsBuy.xaml.cs`** - Code-behind with application logic
- **`App.xaml`** - Application-level resources and startup configuration
- **`App.xaml.cs`** - Application startup logic
- **WPF Framework** - Uses Windows Presentation Foundation for the desktop GUI

### Key Features Implemented
- **MVVM-style data binding** for real-time UI updates
- **Event-driven programming** for button clicks and user interactions
- **Mathematical calculations** for point buy costs and ability modifiers
- **State management** for tracking ability scores and remaining points
- **UI styling** with custom button layouts and visual feedback

### Learning Goals Achieved
This project helped me learn:
- Desktop application development with WPF
- C# programming fundamentals
- Event handling and user interface design
- Mathematical logic implementation
- Project structure and file organization
- Building and packaging Windows applications

## D&D 5e Point Buy Rules

The standard point buy system in D&D 5e works as follows:
- Start with 27 points to spend
- All ability scores begin at 8
- Raising a score from 8-13 costs 1 point per increase
- Raising a score from 14-15 costs 2 points per increase
- Maximum ability score before racial bonuses is 15
- The six ability scores are: Strength, Dexterity, Constitution, Intelligence, Wisdom, and Charisma

