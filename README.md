# Retro Game Store Final Project

An ASP.NET Core Razor Pages web application for browsing and purchasing retro video games across older platforms (Game Boy, Dreamcast, SNES, PS1, etc.). Developed using a shortened 2 sprint process. This project is the final for CIS 3285.

## Features

- **Home Page:** Displays popular titles and currently discounted games, along with links for the catalog and cart.
- **Format Filtering:** Browse and search inventory by console format.
- **Cart Service:** Add items to a cart for a future purchase.
- **Item Customization:** Add optional services to orders, like a fresh battery for cartridge games, with dynamic price calculation.
- **Images:** Each game has a box art image to increase the website's aesthetic appeal.

## Architecture & Design Patterns

- **Inheritance:** `RetroGame` base class extended by `CartridgeGame` and `DiscGame` for format specific attributes.
- **Decorator Pattern:** Stackable `IOrderItem` decorators (`SaleDiscountDecorator`, `NewSaveBatteryDecorator`, `ProtectiveCaseDecorator`) dynamically modify item pricing and descriptions.
- **Dependency Injection & Interfaces:** Services and repositories (`IGameRepository`, `IOrderPricingService`) are registered in `Program.cs` and passed via constructor injection.
- **Single Responsibility Principle:** Data access and pricing logic are separated into dedicated classes to remove bloat.
- **Async/Await:** Asynchronous database queries and file I/O operations.

## Image and Font Assets

- Images for game covers were downloaded from two websites: 'https://www.thecoverproject.net/' and 'https://archives.bulbagarden.net/wiki/Main_Page'
- Early GameBoy font (logo and catalog images): https://www.dafont.com/early-gameboy.font
- Cart icon: https://pngtree.com/so/cart-icon

## Project Structure

```text
RetroGameStore/
├── Data/          # Database and repository classes
├── Decorators/    # IOrderItem interface and decorators
├── Models/        # RetroGame inheritance hierarchy
├── Pages/         # Razor Pages
├── Services/      # Pricing export services
├── wwwroot/       # Static assets 
└── Program.cs     # Service registration
