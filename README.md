This document provides the record of the use of selected Artificial Intelligence (AI) during the development of the 3D Star Chart application i.e 01Assingment1_AIprogramming_3DstarChart.

It contains the prompts submitted to AI, the complete responses received, generated source code, explanations, critical evaluations, debugging activities and corrections.

All significant AI interactions will be documented in chronological order to demonstrate how AI was used as a development assistant rather than as a replacement for independent programming and problem-solving.

All generated code will reviewed, tested and modified where necessary before being incorporated into the project.

# AI Programming Log

## Feature 1: The Star Chart 

Branch: `feature1-create-star-chart`
AI tools: GitHub Copilot (model: GPT-5.6 Luna) 

---
## 1.1 Star class implementation

Star.cs class was created within the models where following instructions were entered as comments.

### Star.cs 

``` 
// Namespace: StarChart3D.Models (WPF, .NET 10)
// Star: one row from an HYG-style star catalogue CSV.
// Do not load or parse files here.
// Values are set when the star is created and cannot be changed afterwards.

// Identity: id (required), proper name (may be missing).
// Do not generate display or catalogue names yet.

// Catalogue numbers: hip, hd, gl. All optional, so don't use 0 for missing.

// Position: x, y, z and dist, all in parsecs. x, y and z are required.
// dist of 100000 or more means unknown or doubtful: treat it as missing.
// Also provide distance in light years, missing if dist is missing.

// Light: mag, absmag, spect, ci, lum. All optional.

// Naming and multiple systems: bayer, flam, con (for naming later),
// comp_primary (id of the system's primary star). All optional.

// Blank optional values must be null, never 0 or an empty string.

// Add XML documentation to every public member.
```
