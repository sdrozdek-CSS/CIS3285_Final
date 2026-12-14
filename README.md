# Retro Game Store Final Project

An ASP.NET Core Razor Pages web application for browsing and purchasing retro video games across retro platforms (Game Boy, Dreamcast, SNES, PS1, etc.). Developed using a shortened 2 sprint process. This project is the final for CIS 3285.

## Features

- **Home Page:** Displays popular titles and currently discounted games, along with links for various platforms.
- **Format Filtering:** Browse and search inventory by console format.
- **Item Customization:** Add optional services to orders, like a fresh battery for cartridge games, with dynamic price calculation.

## Architecture & Design Patterns

- **Inheritance:** `RetroGame` base class extended by `CartridgeGame` and `DiscGame` for format specific attributes.
- **Decorator Pattern:** Stackable `IOrderItem` decorators (`SaleDiscountDecorator`, `NewSaveBatteryDecorator`, `ProtectiveCaseDecorator`) dynamically modify item pricing and descriptions.
- **Dependency Injection & Interfaces:** Services and repositories (`IGameRepository`, `IOrderPricingService`) are registered in `Program.cs` and passed via constructor injection.
- **Single Responsibility Principle:** Data access, pricing logic, receipt exporting, and page handlers are separated into dedicated classes to remove bloat.
- **Async/Await:** Asynchronous database queries and file I/O operations.

## Project Structure

```text
RetroGameStore/
├── Data/          # Database and repository classes
├── Decorators/    # IOrderItem interface and decorators
├── Models/        # RetroGame inheritance hierarchy
├── Pages/         # Razor Pages (.cshtml and .cshtml.cs)
├── Services/      # Pricing export services
├── wwwroot/       # Static assets 
└── Program.cs     # Service registration
