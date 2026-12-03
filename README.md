

<img width="1878" height="1350" alt="image" src="https://github.com/user-attachments/assets/3a9d4652-bf60-4575-9719-e7de18610a9a" />


# LinguaForge — Language Construction Application

**LinguaForge** is a desktop application developed in C# using WPF and SQLite. It is designed to support the creation and management of constructed languages through customizable phonetic systems, morphemes, roots, affixes and word forms.

The project was developed as an object-oriented programming application and focuses on combining linguistic data management with a graphical user interface and a relational database.

## Overview

LinguaForge provides a structured environment for creating and organizing linguistic elements.

Users can define an alphabet, manage linguistic components and generate different word forms based on the available language data.

The application uses a modular architecture to separate data models, linguistic logic, database operations and graphical interface components.

## Features

- **Alphabet Management** — create and manage letters and phonetic symbols.
- **Phonetic System** — organize phonetic elements used in the constructed language.
- **Root Management** — create, store and manage word roots.
- **Affix Management** — define and organize prefixes, suffixes and other affixes.
- **Morpheme Generation** — generate linguistic elements using the application's generation logic.
- **Word Forms** — work with different forms of words.
- **Dictionary** — create and manage a personal dictionary.
- **Database Integration** — persist linguistic data using SQLite.
- **Graphical Interface** — navigate between different application sections through a WPF interface.

## Application Interface

The application is organized into several functional sections:

| Section | Description |
|---|---|
| Letters | Manage alphabet symbols and phonetic elements |
| Forms | Work with generated word forms |
| Roots | Create and manage word roots |
| Dictionary | Store and organize vocabulary |
| Affixes | Manage linguistic affixes |

## Technologies

- **C#** — primary programming language.
- **.NET** — application development platform.
- **WPF (Windows Presentation Foundation)** — desktop graphical user interface.
- **SQLite** — relational database for persistent storage.
- **SQL** — database queries and data manipulation.
- **Object-Oriented Programming** — application architecture and domain modeling.

## Object-Oriented Programming

A major objective of this project was to apply fundamental object-oriented programming principles.

### Abstraction

Abstract classes are used to define shared behavior and common structures for linguistic components.

Examples include:
- `Model`
- `Morpheme`

### Inheritance

Inheritance is used to organize related application components into class hierarchies.

Examples include:
- `WordDictionaryModel`
- `RootModel`
- `AffixModel`
- `RootSystem`
- `AffixSystem`

### Encapsulation

The application uses classes to organize data and operations, with access modifiers controlling access to internal members.

### Polymorphism

Interfaces and shared abstractions provide a foundation for implementing common operations across different application components.

The project also uses generic interfaces to organize CRUD-related functionality.

## Architecture

The application separates its responsibilities into several logical components:

- **Models** — represent linguistic entities and application data.
- **Database** — handles SQLite database operations.
- **PhoneticSystem** — manages phonetic and alphabet-related functionality.
- **DictionarySystem** — handles dictionary-related operations.
- **WordManager** — coordinates word-related functionality.
- **Language** — represents language-related data and functionality.
- **WPF Windows** — provide the graphical interface.

The project contains more than 10 classes, reflecting an object-oriented approach to application development.

## Database

LinguaForge uses SQLite to store linguistic information persistently.

The database contains separate structures for different types of linguistic data, including:

- Roots
- Affixes
- Alphabet symbols
- Dictionary entries
- Parts of speech
- Grammatical information

This approach allows linguistic elements to be stored and managed independently.

## Learning Objectives

This project provided practical experience with:

- C# application development.
- Object-oriented software design.
- Classes, abstract classes and interfaces.
- Inheritance and encapsulation.
- Generic programming concepts.
- WPF desktop application development.
- SQLite database integration.
- Relational data modeling.
- Separating application logic from the user interface.
- Designing a multi-component software application.

## Future Improvements

Potential areas for further development include:

- Improving the application architecture.
- Expanding linguistic generation algorithms.
- Strengthening encapsulation and polymorphic behavior.
- Improving database management and validation.
- Adding more advanced grammatical rules.
- Enhancing the graphical interface and user experience.

## Disclaimer

LinguaForge is an individual academic and educational project developed as part of an object-oriented programming course.

It represents an ongoing exploration of C#, object-oriented programming, desktop application development and database integration.

---

**Author:** [kurunukoleh](https://github.com/kurunukoleh)

**Repository:** [Programowanie_Obiektowe_Project_Kyryniuk_Oleh_w73106](https://github.com/kurunukoleh/Programowanie_Obiektowe_Project_Kyryniuk_Oleh_w73106)
