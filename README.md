# Practicode 2 - HTML Selector and Parsing Project

A lightweight C# project focused on understanding HTML structure, element trees, and CSS-like selector matching. This repository is designed as a learning exercise for DOM-inspired behavior in .NET, using HTML tags, element relationships, and query logic to model a simplified web page structure.

## Overview

This project explores how HTML content can be represented as a tree of elements and how those elements can be traversed, filtered, and selected based on tag names, IDs, and CSS-style classes.

The codebase includes:

- `HtmlElement`: a node model that stores tag metadata, parent/child relationships, attributes, and traversal helpers
- `Selector`: logic for parsing selector expressions and comparing them against HTML elements
- `HtmlHelper`: support for loading tag metadata from JSON files
- `Program.cs`: a sample entry point and early prototype/test logic

## Architecture

The project follows a simple object-oriented structure:

- `practicode2_kravitz_yaeli/HtmlElement.cs` defines the HTML element model and tree traversal methods
- `practicode2_kravitz_yaeli/Selector.cs` defines selector parsing and matching behavior
- `practicode2_kravitz_yaeli/HtmlHelper.cs` loads HTML tag definitions from JSON files
- `practicode2_kravitz_yaeli/HtmlHelperBase.cs` contains experimental parser scaffolding
- `JSON Files/` stores tag definitions for standard HTML tags and void elements

## Technologies

- C#
- .NET 8
- Console application
- JSON-based tag metadata

## Prerequisites

Make sure the .NET SDK is installed:

- .NET 8 SDK

## Setup

1. Clone the repository.
2. Open the project folder.
3. Restore dependencies:

```bash
dotnet restore
```

4. Build the solution:

```bash
dotnet build
```

5. Run the project:

```bash
dotnet run --project practicode2_kravitz_yaeli/practicode2_kravitz_yaeli.csproj
```

## Usage

This project is currently a prototype for learning how to:

- build a tree from HTML-like content
- traverse elements through descendants and ancestors
- match elements using selectors such as tag, ID, and class-based queries
- parse HTML-related metadata from JSON files

The current implementation is educational and can be extended to handle real HTML parsing, nested selectors, attribute extraction, and full DOM-like operations.

## Example Concepts

The code demonstrates the following ideas:

- parent-child element relationships
- class and ID extraction from attributes
- selector splitting and matching
- traversal of HTML nodes
- JSON-driven tag definitions for HTML knowledge bases

## GitHub Summary

### English
C# .NET project for building an HTML element tree, querying nodes with selectors, and exploring tag parsing for web page structure analysis.

### Hebrew
פרויקט C# .NET לבניית עץ HTML, חיפוש אלמנטים לפי Selectors וניתוח תגיות דינמיות. פרויקט לימודי לניתוח מבנה דפי אינטרנט.

### Topics
- html
- csharp
- dotnet
- parser
- selectors
- html-parsing
- web-development
- learning-project

## Notes

This repository is focused on educational experimentation rather than a production-ready HTML parser. It is best suited for practice, understanding DOM-like models, and learning selector logic in C#.
