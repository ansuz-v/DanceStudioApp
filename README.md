# Final OOP Assignment 2026 — [ Standard Track ]
**Author:** Anna Vasiljeva  
**Student Code:** st77883  
**Date of Development:** May 2026  
**Course:** Object-oriented Programming (EN Part-time)  
**Laboratory work topic:** Dance Studio Management System



## System Description

The main idea of this laboratory work was to create an application that would help to manage a dance studio. The purpose of the application is to help studio owners manage their clients, subscriptions, and class schedules easily in one place.

**What it can do now:**
Right now, it is a console application (CLI). You can use it to register new customers, create new dance classes, book customers into those classes, and buy different types of subscriptions (like a Class Pack or Unlimited). When customer books a class, the lesson is debited from his subscription. If customer cancels the class, then depending on the particular class cancellation policy, he may or may not get the refund.  
Application also has a fully working waitlist - if a class is full, the customer goes to the waitlist, and if someone cancels, the waitlisted person gets the spot automatically.

**How it can be extended:**
Because the code is separated into layers, it is very easy to extend. In the future, the `InMemoryDatabase` can be replaced with a real SQL database, or the Console UI can be replaced with a real Web API without changing how the `DanceClass` or `Booking` works.  
The application covers only the basic functionality, but there are still many business cases (e.g. such as existing dance class cancellation and providing refunds to all customers) that were not implemented because, in such cases, development could have continued for a long time, and this is not what is needed for this work.



## Getting Started & How to Run

This project is a standard console application. It does not require any complex databases or external web servers to run. 

### Technologies Used
* **Language:** C# 
* **Framework:** .NET (Console Application)
* **Libraries:** No external third-party libraries were used. The project relies strictly on standard C# libraries (`System`, `System.Collections.Generic`, etc.) to demonstrate pure Object-Oriented Programming and Design Patterns

### Prerequisites
To run this application, you must have the **.NET SDK** installed on your computer.

### How to Run the Program
1. Extract the project archive or clone the repository.
2. Open a terminal or command prompt.
3. Navigate into the root folder of the project (where the `DanceStudioApp.csproj` file is located).
4. Type the following command and press Enter:
   ```bash
   dotnet run



## Explanation of Architecture

Project is split into separate folders so the core logic does not depend on the console or the database.

Here is the folder structure used:

* **`Domain/`**  
This is the core. It holds the main models like `Customer`, `DanceClass`, `Booking`, and the rules (Policies and Subscriptions). It has no external dependencies.
* **`Application/`**  
This holds the business logic, like `BookingService` and the `WaitlistObserver`. It uses the Domain models to do the work.
* **`Infrastructure/`**  
This folder contains the tools to run the app, like the `InMemoryDatabase` to store data and `ConsoleNotificationService` to print messages.
* **`Presentation/`**  
This handles the user interface. It contains the menu loops and the `Commands` that read user input from the keyboard.



## Explanation of Used Design Patterns

Four design patterns were used in this project to follow SOLID principles and make the code clear, scalable and maintainable.

**1. Observer Pattern**  
It gets used for the waitlist system (`WaitlistObserver` and `IClassObserver`).  

The DanceClass keeps a list of observers. When someone cancels a booking, the class loops through its list and calls the OnSpotOpened() method. The WaitlistObserver hears this and automatically finds the first person on the waitlist to promote them.

**2. Factory Pattern**  
It gets used in the Presentation layer (`CommandFactory`) and Domain layer (`SubscriptionFactory`).

For example, instead of writing the new keyword everywhere in the menu, we send the user's input (like typing "1") to the `CommandFactory`. The factory uses a switch statement to create and return the correct command object (like `BookClassCommand`).

**3. Command Pattern**  
It gets used in the Presentation folder (e.g., `BookClassCommand`, `AddDanceClassCommand`).

Every single action a user can take from the menu is wrapped inside its own separate class. All of these classes implement an `ICommand` interface that has one simple method: `Execute()`.

**4. Strategy Pattern**  
It gets used for the Cancellation Policies (`FlexibleCancellationPolicy`, `StrictCancellationPolicy`).

The `DanceClass` does not hardcode how cancellations work. Instead, it takes an `ICancellationPolicy` object through its constructor. When someone cancels, the class asks this specific policy object to decide if there is a penalty.