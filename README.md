<h1>Pizza Order System – Windows Forms (.NET)</h1>

A desktop pizza ordering application built using C# and Windows Forms (.NET).
The system allows users to build their own pizza by selecting the size, toppings, crust type, and dining option while the application calculates the total price dynamically.

<img width="1277" height="621" alt="image" src="https://github.com/user-attachments/assets/38f20551-f3dc-4c46-975f-795212ea9b58" />


This project was developed while learning Windows Forms GUI development and event-driven programming in C#.

<h3>Features</h3>

The application allows the user to:

<h4>Choose pizza size</h4>
Small
Medium
Large

<h4>Select toppings</h4>

Extra Cheese
Mushrooms
Tomatoes
Onion
Olives
Green Peppers

<h4>Choose crust type</h4>

Thin crust
Thick crust

<h4>Select where to eat</h4>

Eat In
Take Out

 Automatically calculate the total price
 Reset the order form
 Confirm order with a confirmation message
 Show an estimated preparation time for the order.

<h3>Concepts Practiced</h3>

This project helped practice several important C# and Windows Forms concepts:

Event-driven programming
RadioButtons and CheckBoxes
Enumerations (enum)
Dynamic UI updates
Price calculation logic
Form resetting and default initialization
MessageBox confirmations
Working with DateTime

<h3>How the Application Works</h3>

1️ The user selects the pizza size.
2️ The user chooses toppings (each topping adds an extra cost).
3️ The user selects crust type.
4️ The user chooses Eat In or Take Out.
5️ The application updates the order summary and total price automatically.
6️ When clicking Order Pizza, the system confirms the order and shows an estimated ready time.

<h3>Pricing Logic</h3>

Base prices:

Pizza Size	Price
Small	30
Medium	40
Large	50

Extra toppings:

Each topping adds 5 to the total price.

Additional cost:

Thick crust adds extra cost.
The system dynamically updates the total price whenever the user changes any option.

<h3>Technologies Used</h3>

C#<br>
.NET Framework<br>
Windows Forms<br>

<h3>Learning Purpose</h3>

This project was created to practice GUI programming in C# using Windows Forms, focusing on how user interface components interact with application logic to produce dynamic results.
