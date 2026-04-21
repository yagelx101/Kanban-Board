Kanban Board System 📋

Project Overview 🎯

A comprehensive project management application that allows users to organize and prioritize projects using boards, lists, and cards.

Designed to support agile development, helping teams visualize workflows, keep members in the loop, and maintain a steady pace of task completion.

Features a robust Graphical User Interface (GUI) to intuitively manage boards, columns, and assigned tasks.

System Architecture & Design 🏗️

Language: C#

Architecture Pattern: N-Tier Architecture, strictly separating the system into Frontend, Service Layer, Business Layer, and Data Access Layer.

GUI Framework: WPF (Windows Presentation Foundation) utilizing the MVVM (Model-View-ViewModel) architectural pattern.

OOP Principles: Extensive application of core Object-Oriented principles including Encapsulation, Abstraction, Interfaces, and Inheritance.

Key Features ✨

User Authentication: Secure registration and login system with strict password validation and unique email enforcement.

Board Management: Users can seamlessly create, delete, join, and leave boards. Board owners have the ability to transfer ownership to other members.

Workflow Control: Columns (Backlog, In Progress, Done) support customizable limits on the maximum number of active tasks to prevent bottlenecks.

Task Management: Board members can add, assign, edit, and move tasks across columns based on specific agile movement rules.

Data Persistence: SQLite database integration ensuring all users, boards, and tasks are safely persisted and automatically restored upon system load.

System Logging: Integrated log4net framework for tracking important events, system flows, and handling anomalous errors gracefully.

Project Structure 📁

Backend: The core library project containing the Service, Business, and Data Access layers.

Frontend: The WPF project handling all graphical user interactions and views.

BackendTests: A console application executing automated acceptance tests directly against the Service Layer using JSON formatted communication.

BackendUnitTests: An NUnit project containing unit tests built using Test-Driven Development (TDD) methodologies and the 3A (Arrange, Act, Assert) pattern.

Technologies & Tools 💻

C# (.NET)

WPF (Windows Presentation Foundation)

SQLite

log4net

NUnit Framework

Git & GitHub Flow
