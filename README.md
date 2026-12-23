# Tile Grout Material Estimator

Estimate grout volume, product mass, and whole bags needed for a rectangular tiled surface.

![Sample run from Tile Grout Material Estimator](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Use rectangular tiles, uniformly spaced joints, fill depth and the product's mixed density. The geometric estimate ignores joints at the outer edge.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.

## Report field `leftover_kg`

Estimated surplus grout in kilograms after buying whole bags, rounded to two decimals.

Every JSON object must have unique field names, including nested records.
