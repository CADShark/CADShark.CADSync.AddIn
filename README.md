# CADShark.CADSync.UI

# CADSync for SOLIDWORKS

**CAD Integration & Engineering Documentation Automation**

CADSync for SOLIDWORKS is a CAD integration and engineering automation module developed to extend SOLIDWORKS capabilities and streamline engineering design workflows.

The module provides a unified interface for working with CAD model structures, managing engineering attributes, configuring drawing formats and automating the preparation of engineering documentation.

A key objective of CADSync is to automate the preparation of engineering drawings and documentation in accordance with **GOST and ESKD standards**, reducing repetitive manual operations and ensuring consistent engineering data throughout the design process.

The solution is built on C# and .NET Framework 4.8 and integrates directly with SOLIDWORKS through its COM API.

## Key Features

### 1. CAD Assembly Structure Management

CADSync provides a dedicated **Assembly Structure** window that represents the hierarchy of a SOLIDWORKS model.

Key capabilities:

- Display assembly structures, subassemblies and individual components.
- Group identical components into a single entry with an aggregated quantity.
- Browse component properties and engineering attributes.
- Display component previews.
- Configure visible columns and engineering attributes.
- Filter object types displayed in the assembly structure.
- Customize keyboard shortcuts for frequently used commands.
- Open selected documents and associated drawings directly from the structure tree.

The interface allows engineers to access important assembly information without switching between multiple SOLIDWORKS documents.

![Show the assembly hierarchy, component properties, quantities and preview panel.](https://github.com/CADShark/CADShark.CADSync.AddIn/blob/master/docs/images/assembly-structure.png)


### 2. Engineering Attributes and Parameter Management

The module provides tools for defining and managing engineering attributes associated with CAD documents and assembly components.

Supported capabilities:

- Create custom engineering attributes.
- Assign attributes to documents, configurations or individual component instances.
- Define attribute values manually, select them from predefined lists or calculate them using formulas.
- Configure mandatory attributes.
- Apply parameters to individual or multiple selected components.
- Use predefined reference lists, such as material catalogs.
- Display assigned values directly in the assembly structure.

Formula-based attributes can reference other fields in the assembly structure, enabling automated calculation and propagation of engineering information.

![Show configurable columns and engineering attributes.](https://github.com/CADShark/CADShark.CADSync.AddIn/blob/master/docs/images/attribute-settings.png)

![Show parameter selection and value assignment.](https://github.com/CADShark/CADShark.CADSync.AddIn/blob/master/docs/images/set-parameter.png)

### 3. Document Properties and Engineering Data

CADSync provides a document properties interface for entering and managing engineering information during the design process.

The document properties card is available when working with parts, assemblies and drawings.

Key capabilities:

- Enter and edit engineering document properties.
- Use predefined lists and reference values.
- Manage document identification and engineering metadata.
- Configure mass values, precision and measurement units.
- Maintain engineering information used by drawing title blocks and automatically generated specifications.

The document properties are designed to serve as a consistent source of engineering data throughout the documentation workflow.

![Show the complete document properties card, including the title block fields.](https://github.com/CADShark/CADShark.CADSync.AddIn/blob/master/docs/images/document-properties.png)

### 4. Drawing Formats and Title Block Automation

CADSync provides functionality for preparing engineering drawings using formats and title blocks in accordance with **GOST and ESKD standards**.

The module supports standard drawing sheet formats as well as additional formats that are multiples of standard sizes.

Key capabilities:

- Select drawing sheet templates.
- Configure standard drawing formats and their dimensions.
- Set horizontal or vertical sheet orientation.
- Configure format multiples.
- Define sheet zoning and zone divisions.
- Automatically populate drawing title blocks using engineering properties stored in the model.
- Support different types of engineering documentation.
- Add custom document types and their corresponding document codes.

#### Automatic Title Block Population

One of the main capabilities is the automatic population of drawing title blocks using data previously entered in the model properties or the document properties card.

After inserting a model view into a drawing, CADSync automatically transfers the corresponding engineering data into the drawing title block.

For multi-sheet drawings, the title block can also be populated on subsequent sheets after inserting a model view.

This approach reduces manual data entry and helps maintain consistency between 3D models and 2D engineering documentation.

#### Custom Engineering Document Types

The module allows users to extend the available list of engineering document types.

New document types can be defined together with their document codes, allowing the system to accommodate additional documentation requirements.

![Show format selection, orientation, multiplicity and sheet zoning.](https://github.com/CADShark/CADShark.CADSync.AddIn/blob/master/docs/images/drawing-format-settings.png)


## Technical Architecture

CADSync for SOLIDWORKS is implemented as a modular .NET Framework 4.8 class library.

The solution separates user interface components, application services, domain abstractions and infrastructure implementations.

Main architectural areas:

| Component | Responsibility |
|---|---|
| UI | Windows Forms user interface and engineering workflows |
| Application | Application services and coordination of CAD operations |
| Domain | Models, abstractions and core engineering concepts |
| Infrastructure | SOLIDWORKS API integration and external component implementations |
| Traverse | CAD document and assembly structure traversal |
| Drawing | Drawing-related operations and format handling |
| Attribute | Engineering attribute management |
| Stamp | Drawing title block and engineering document data operations |

### SOLIDWORKS API Integration

The module interacts with SOLIDWORKS through its COM Interop API.

The implementation includes abstractions for:

- SOLIDWORKS application context.
- Active document access.
- CAD structure traversal.
- Document and configuration property management.
- Component preview generation.
- Drawing-related operations.

Interface-based integration points help separate CAD-specific operations from application services and user interface components.

### Application Design

The implementation uses a combination of:

- Layered application organization.
- Interface-based design.
- Dependency injection.
- Dedicated services for engineering operations.
- JSON-based storage for selected configuration and attribute data.

This structure provides a foundation for extending existing functionality and developing additional CAD integration capabilities.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application development |
| .NET Framework 4.8 | Runtime platform |
| Windows Forms | Desktop user interface |
| SOLIDWORKS COM Interop API | CAD document and model integration |
| DevExpress WinForms | UI components |
| Newtonsoft.Json | JSON serialization and configuration storage |
| Microsoft.Extensions.DependencyInjection | Dependency injection |

## Multi-CAD Development Roadmap

CADSync is being developed with a broader multi-CAD direction in mind.

In addition to the existing SOLIDWORKS implementation, development and support for **Autodesk Inventor** have also started.

The objective is to make the same core engineering functionality and a consistent user interface available in both CAD environments.

This direction will allow engineering teams working with different CAD platforms to use a unified approach to:

- Assembly structure management.
- Engineering attribute management.
- Document properties.
- Drawing format configuration.
- Automated title block population.
- Engineering documentation workflows.

Autodesk Inventor support is under development. The SOLIDWORKS implementation represents the current functional baseline.

## Project Type

- C# Class Library (DLL).
- .NET Framework 4.8.
- Windows desktop environment.
- In-process SOLIDWORKS integration.
- Designed to extend SOLIDWORKS engineering workflows.

This repository contains a library module rather than a standalone executable application.

## Skills and Engineering Competencies

This project demonstrates practical experience in:

- SOLIDWORKS API and COM Interop development.
- CAD application integration.
- CAD assembly structure traversal.
- Engineering data and attribute management.
- Document properties and metadata management.
- Automated engineering drawing preparation.
- GOST and ESKD-oriented documentation workflows.
- Drawing formats and title block automation.
- C# and .NET Framework development.
- Layered software architecture and dependency injection.
- Multi-CAD application development concepts.
