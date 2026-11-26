# HW8 – Transportation Company (C#)

- `enum FuelType { Petrol, Diesel, Electric }`
- Base class `Vehicle` (Brand, Model, Year, Fuel + constructor)
- `virtual void StartEngine()` with a general message
- `Car`, `Truck`, `Motorcycle` call `base(...)` and override `StartEngine()`
- `Info()` returns e.g. `Togg T10X (2024, Electric)`
- `static int Count` counts created vehicles
- `Vehicle[] fleet` printed and started with `foreach`

## Run
```bash
dotnet run
```
