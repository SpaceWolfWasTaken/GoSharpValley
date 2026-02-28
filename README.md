# GoSharp Valley

## Description

A C# implementation of [ClearCode's](https://www.youtube.com/@ClearCode)  wonderful "Recreate Stardew Valley in Godot & and master advanced Godot concepts" [tutorial](https://www.youtube.com/watch?v=jIKuiUdCsuo).

Certain lines of code have been implemented in a slightly different way for either:
- Efficiency purposes (e.g. creating helper classes/methods for data, instead of having everything be key-value pairs).
- Due to differences between C# and GDScript (e.g. using an interface for certain functions in C# while the GDScript equivalent relies on duck typing (although "dynamic" could be used in C# as well instead of relying on interfaces)).
- Utilizing OOP concepts (e.g. relying on encapsulation and making public only the variables (or their getter/setter) that are used by other parts of the system).
Naturally, this implementation could be improved upon in many areas.

A workflow has also been created for release automation.

Mac support, while implemented in the ci, is not set for release.

This is due to not having an apple developer account. Meanwhile the steps on the end-user's side to allow an un-signed application to run is unncessarily convoluted and simply unncessary for a project of this scope.

## Gameplay
A farming simulation where you can plant and grow crops.
- Use WASD to move. 
- Use Tab to skip the day.
- Use Q or E to cycle through tools.
- Use C while holding the Seed tool to cycle through crop seeds.
## Some examples of code differences
Using models and helper methods in C# to store object data as opposed to relying completely on dictionaries.
![Using models and helper methods in C# to store object data as opposed to relying completely on dictionaries.](docs/1.png)

Using models and helper methods in C# to store object data as opposed to relying completely on dictionaries.
![Relying on type casts and interfaces for method definitions as opposed to relying completely on runtime inference](docs/2.png)

Using models and helper methods in C# to store object data as opposed to relying completely on dictionaries.
![Encapsulating certain attributes](docs/3.png)