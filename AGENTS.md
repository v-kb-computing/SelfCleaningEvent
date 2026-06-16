# AGENTS.md

This file contains combined instructions for Codex agents covering coding guidelines, unit tests, TDD workflows, and common implementation scenarios.

# General Coding Guidelines
This section provides guidelines for writing both test and production code in the Simulation Engine project. Following these guidelines helps keep the codebase consistent, readable, and maintainable.

## Fields vs Properties
Use properties instead of public, internal, protected, or private fields.

Use auto-properties unless there is a concrete reason not to, for example when the backing field must have a different and more specific type than the property can expose.

Use field-backed properties if auto-properties are not sufficient.

Use an explicit backing field only as a last resort, when no less explicit option solves the design problem.

## Namespaces
Prefer declaring namespaces in `using` directives, and avoid writing full namespaces in front of individual types. If names conflict, resolve the conflict with an alias. Do not use the global namespace.

## Implicit Typing
Use `var` for local variable declarations, except in the small number of cases where the local variable should have a more general type than the expression on the right-hand side.

Simplify generic function calls to use type inference whenever possible. Well-written code basically allows generic type parameters to be inferred, so they can be omitted. If inference is ambiguous, review the code. Explicit generic type parameters should only be used to adjust inference when necessary to pass a parameter of a specific, not necessarily inferred, type.

Use collection expressions to initialize collections whenever possible, preferably together with `var`.

## Code Structure and Organization
### Regions
Use regions to organize code into logical sections. Use the following regions:
- "Fields & constants" - at the top of the class, before the constructor region.
- "Ctor" - for constructors, after the "Fields & constants" region. Private static initializer methods used only by constructors should also be placed in this region, after the constructors.
- "Events" - for events, after the "Ctor" region, if the class declares any events.
- "Commands" - for properties of type `ICommand`, after the "Events" region, if the class declares any commands.
- "Properties" - for properties, after the "Commands" region if the class declares commands, after the "Events" region if the class declares events, or after the "Ctor" region if the class declares neither events nor commands.
- "Methods" - for methods, after the "Properties" region.

Use this structure for both interfaces and classes. For interfaces, the "Fields & constants" region is usually not applicable.

### Files
Each class should be in its own file, named after the class. If a class is partial, all parts of the class should be in files with the same name, but may be placed in different directories, as is done for physical units.

Each interface should be in its own file, named after the interface, unless the interface is empty and serves only as an identification interface. 

## Clean Code Principles
Use Clean Code principles.

## User Story Implementation Strategy & SCRUM Workflow
When implementing a user story, follow the SCRUM workflow. Start by writing unit tests that cover the acceptance criteria of the user story. Then implement the production code to make the tests pass. Finally, refactor the code if necessary to improve its structure and maintainability.
When implementing a user story, follow these steps:
Always create a plan first, and start implementation only after an explicit user's go-ahead. The user explains the required functionality in the way he or she can, pretty much like a stakeholder can do. Your part is to formulate it in a meaningful user story like it is used to be in Scrum.
Staying coherent with what the user asks, keep the user stories as compatc as possible, creating possibly small functional increments, yet with added value each, following the Scrum guidelines.

## SOLID Principles
Use SOLID principles when designing and implementing classes and interfaces.

Avoid explicitly creating dependencies on concrete implementations with the `new` operator. Rely on abstractions and dependency injection to keep code testable.

We use `UnityContainer` for dependency injection. Inject dependencies through ctor-passed DI containers. Consider injecting the DI container itself if necessary; scoped `UnityContainer` instances resolve themselves automatically.

# Unit-Testing Guidelines
This section provides guidelines for writing unit tests in this codebase.

## Testing Frameworks and Tools
Use NUnit as the testing framework for .NET projects. Use only Moq for mocking dependencies. Use Moq's `Verify` methods to verify behavior. Use FluentAssertions to verify values, collections (including enumerables and dictionaries), and other complex objects. Use `action.Should().Throw<ExceptionType>()` to verify exceptions. For asynchronous code, use `async`/`await` and the appropriate FluentAssertions methods.

## Mocking
All injected dependencies must be mocked as instance fields in a unit test class if they are used by most test methods.

In most cases, register injections with the helper's `RegisterInstance` extension, unless there is a specific reason to use another registration style.

## Code Structure and Organization
Test classes should be named `[TargetClassName]_Tests` and placed in the same namespace as the target class, but in a separate test project. Test class files should be placed in a folder structure that mirrors the production code structure. The test project should match the production project name and add the `.Tests` suffix.

Test classes should be decorated with:
- `[TestFixture]`
- `[TestOf(typeof([TargetClassName]))]`

## Local Naming
All mocks must be named with the `Mock` suffix, for example `repositoryMock`. This applies to both instance fields and local variables.

An instance of the tested class must always be named `target`, with no additional qualifier. If an abstract class is tested, the test class must contain a `targetMock` field of type `Mock<TargetClass>`, created in the setup method. The target class ctor is called the first time `targetMock.Object` is accessed, so the `target` instance must be created in the appropriate section of the test method.

## From Verify to Setup
If one test verifies that a mocked dependency method is called, then a later test will often set up that same method to return an expected value under the previously verified conditions. In other words, a `Verify` from one test can move up into the arrange section of a later test and become a setup.

## AAA Pattern
Test methods must always follow the Arrange-Act-Assert (AAA) pattern for clarity and maintainability: set up preconditions and inputs (Arrange), execute the code under test (Act), and verify the results (Assert).

Even if it looks artificial, prefer giving each test a local `expected` variable. Whenever the test logic allows it, declare and initialize `expected` at the top of the arrange section, so the test criterion is easy to find. For example, if a target property is expected to be `true`, declare `var expected = true;` at the top of the arrange section. If a property or method return value is tested, the act section must declare an `actual` variable as the counterpart of `expected`. The assertion is then `actual.Should().Be(expected);` or `actual.Should().BeSameAs(expected);`, depending on whether the type is a value type or a reference type.

When there is no `expected`/`actual` pair:
- Test that the method throws an exception.

If the expected value is only known after the act section, declare it in the assert section. For example, if testing that a ctor adds itself to outbound fluxes, `expected` is `target`, so write `var expected = target;` in the assert section and then check that `expected` is contained in the outbound fluxes.

If the test name begins with `Ctor_` or `Constructor_`, create the target instance in the act section, even if the target instance is created as a mock, for example when testing an abstract class. In that case, `var target = targetMock.Object;` should be in the act section.

## `Verify` Guidelines
When verifying mocked method or property calls, use the following sequence:
- First, verify that the method was called the expected number of times with any arguments, for example `repositoryMock.Verify(r => r.Save(It.IsAny<Entity>()), Times.Once);`.
- Then, if necessary, verify that the method was called with specific arguments, for example `repositoryMock.Verify(r => r.Save(It.Is<Entity>(actual => actual.Id == expectedId)));`. In this step, verify only arguments, not call counts. Verify each argument in a separate statement. For instance, if a method is expected to be called with an entity that has `Id` and `Name` properties, the first verify statement should verify `Id`, and the second should verify `Name`.

## Typed vs Untyped Expressions
The base code contains smart physical unit types and overloaded operators for calculations. In tests involving physical units, avoid `Value` accessors and prefer typed arithmetic.

# TDD Pattern

Development and, where possible, bug fixing follow the TDD pattern. This section provides guidelines for Test-Driven Development (TDD).

The TDD cycle consists of three main steps: Red, Green, Refactor.

## Step 1: Red - Write a Failing Test
### User Input:
The user provides one of the following inputs to the agent:
- A test class where individual tests are placeholders containing only `Assert.Fail("not implemented");`. In this case, the test name describes the behaviour the test should cover, and the agent should generate test bodies with the necessary mocks (see [mocking](#mocking)). If the target production class already exists but does not implement the expected behavior, the tests should fail. The target class may not yet have the semantics implied by the test names. In that case, the agent should create test bodies based on the test names and expected behavior, then discuss the class semantics with the user. It is acceptable if the test code is not compilable at this stage.
- A production class stub decorated with [`ExposedEquationAttribute<T>`](./Simulation.Core.DataLayer/Attributes/ExposedEquationAttribute(T).cs), as detailed in [Information Source](#information-source).
- A reference to a specification file describing the class hierarchy for complex equation classes that create sub-equations.
- A user story in a specification file, where the expected behavior is described in words. In this case, the agent should generate test method stubs with `Assert.Fail("not implemented");` and test names that describe the expected behavior. The agent should then discuss the expected behavior with the user to clarify any doubts and ensure that the generated tests reflect the intended functionality. In this case, the generated test suite is regarded as detailed design with elements of CRC design (Class Relationship Cards).

### Generating Test Data for Parametrized Disparity Tests
If the user provides an equation target stub class with an appropriate equation expression in its `LaTeX` property, the agent should use this expression to understand the expected behavior and generate relevant test data.

If the user provides test method stubs decorated only with `[Test]` but with parameters, the agent should replace `[Test]` with `[TestCaseSource]` and generate a test data source for the test. The test case source should be decorated as in [this example](./Simulation.Cfd.Tests/Equations/EnergyFlow/Heat/EqHeatConductionToWetWall_Tests.cs#L602-L653): the tuple should have named fields, and the field names should match the user-provided parametrized test arguments.

If the target equation class is not decorated with an equation expression, the agent should stop generating disparity and partial derivative tests and ask the user to provide the equation expression in LaTeX format. The user should provide the expression in the format described above. The agent should verify that the expression matches the expected format, content, and meaning of related equations as far as possible, judging by names and units. If there is any doubt, the agent should stop and ask the user for clarification. If the expression is valid, the agent should generate disparity and partial derivative tests as described below.

If the user has provided no `Disparity` test method stubs, the agent should generate test data and a single test method for testing non-zero disparity with that test data. Implement a parametrized test with the following parameters:
- First, all quantities that reflect `RelatedEquations`, in the order in which they are tested.
- Then the target's `Unknown`.
- Finally, the expected disparity value.

The test method should be decorated with `[TestCaseSource]`, and the test data source should be generated as described above. Verification of non-zero disparity tests should use [`RelativeDeviationFrom<TQuantity>`](./Physics/Units/Extensions/Extensions.cs) and choose a sufficiently large disparity to avoid `0/0` issues. The tolerance of `RelativeDeviationFrom<TQuantity>` should be no greater than `1e-12`, but try the default value first (`double.Epsilon`). Test method parameter names should match the named test data tuple and follow the LaTeX expression, except for the unknown, which should always be named `unknown`.

Generate another disparity test for the case where `Disparity` is expected to return exactly zero. This test does not need to be parametrized, but it should use a non-zero value for the target's `Unknown` and non-zero values for all related equations' quantities. The test should verify that `Disparity` is exactly zero.

### Generating Disparity Tests
By default, unless specific instructions are provided, the agent should complete disparity tests to match the previously generated test data. Value comparison for definitely non-zero values should use typed [`RelativeDeviationFrom<TQuantity>`](./Physics/Units/Extensions/Extensions.cs). Once the agent understands the method behaviour, it should generate a separate test for the case where `Disparity` is expected to return zero. This zero-disparity test does not need test case data, but should use a non-zero value for the target's `Unknown`.

### Generating Partial Derivative Tests
Partial derivative tests should be parametrized with the same test data as the non-zero disparity tests, with `expected` ignored using `_`.

There should be one parametrized partial derivative test for the derivative wrt each related equation and the target's own unknown (wrt self).

For an explicit equation, the PD test wrt self should verify that the PD value is dimensionless minus one, because we normally expect an explicit equation's disparity to subtract the unknown from the equation function.

For tests wrt other equations, and for tests wrt self for an implicit equation, the PD test should calculate the expected value as a central finite difference unless the user has specified a different expectation. Use the pattern in [EqCondensateVolume_Tests](./Simulation.Cfd.Tests/Equations/MediumFlow/TransPhase/EqCondensateVolume_Tests.cs#L299-L452). For relatively simple equations where the expected return value can be explained clearly in plain text, the agent is encouraged to calculate the expected value analytically, as in [EqPhaseLocalResistance_Tests](./Simulation.Cfd.Tests/Equations/MediumFlow/Resistance/EqPhaseLocalResistance_Tests.cs). If unsure which approach applies, ask the user for clarification.

### Setting Up Edge Equations for Testing
Edge equations are equations associated with flow elements: [`IMediumFlow`](./Simulation.Cfd/Interfaces/MacroElements/IMediumFlow.cs) or its descendants for medium flow equations, [`IEnergyFlow`](./Simulation.Cfd/Interfaces/MacroElements/IEnergyFlow.cs) for energy flow equations, or [`IFlow`](./Simulation.Cfd/Interfaces/MacroElements/IFlow.cs) for both.

Specific edge equations require access to their parent edge's inlet and outlet equations. At construction time, the parent edge's inlet and outlet should always be assumed to be unassigned. Therefore, tests should set up inlet and outlet nodes and their equations after creating the target instance. Tests must create the target instance first, using the test class's `CreateTarget()` method, and only then set up the inlet and outlet nodes and their equations before returning the target instance. This reflects the real behaviour.

## Completing the Red Step
The red phase is complete when the tests run and fail because production code is missing, not because setup is incomplete. The agent should run the tests in scope and confirm that failures are caused by production code. Some tests may legitimately be green even before production code is implemented. For example, a zero-disparity test can be green when the target method is not implemented at all, because the default return value of `double` is zero. In that case, the agent should inspect the codebase and confirm that the green test is legitimate.

## TDD Bug-Fixing Workflow
When fixing a bug, after finding the reason in the code, the agent should first write a unit-test that reproduces the bug in the meaning that the bug manifests in the application, following the same TDD pattern. The test arrange section should setup the bug conditions, and the test should fail due to the bug in the same way as it manifests in the application. The test should be added to the appropriate test class. Then, the agent should implement the fix in production code, and finally verify that the test passes.

# Implementation Guidelines for Equations
This section provides guidelines for implementing equations in the codebase.

## Information Source
The primary source of information for implementing an equation class is the equation expression in LaTeX format. It should be provided in the `LaTeX` property of [`ExposedEquationAttribute<T>`](./Simulation.Core.DataLayer/Attributes/ExposedEquationAttribute(T).cs), which decorates the equation class. The LaTeX expression should use one of the following formats:
- for an explicit equation: `[Unknown]: F(X_i) - Unknown=0`,
- for an implicit equation: `[Unknown]: F(X_i, Unknown) = 0`.

If the LaTeX expression is absent, the agent should not generate disparity or partial derivative code. Instead, it should stop and ask the user to provide the equation expression in the expected format.

The agent should verify that the provided expression matches the expected format, content, and meaning of related equations as far as possible, judging by names and dimensions. If there is any doubt, the agent should stop and ask the user for clarification. If the expression is valid, the agent may generate `Disparity` and `PartialDerivative` code when asked.

## Trivial Linear Combinations
If the equation expression is a trivial linear combination of the unknown and related equations, with coefficients only `+1` or `-1`, the agent should not override `RelatedEquations`, and should not generate disparity or partial derivative code. Instead, it should use `AddOutboundFlux` for coefficient `-1` and `AddInboundFlux` for coefficient `+1`. This should be done in `Ctor`.

## Parameters
All equation constants and parameters, except dimensionless values and integers, should be implemented as [`IQuantity<T>`](./Physics/Units/Core/IQuantity{T}.cs#L37)-typed properties. Use the specific physical quantity type, not the interface type, for these properties.

All such properties, **including** dimensionless values and integers, should have a backing field implemented as a private readonly constant equation [`EquationConstant<T>`](./SimulationCore/Equations/EquationConstant(TUnknown).cs#L18). See [`EqNegativePressureDeltaWeight.DpReg`](./Simulation.Cfd/Equations/MediumFlow/MultiComponent/EqNegativePressureDeltaWeight.cs#L38) for an example.

Dimensionless floating-point values and integers should be backed by readonly [`EquationConstant<Dimensionless>`] fields and cast to the appropriate type when needed.

## Related Equations

## Disparity
The base code contains smart physical unit types and overloaded operators for calculations. If the disparity expression can be calculated using existing operator overloads, do not use the `Value` accessor. Implement the expression with typed arithmetic. If an overloaded operator is missing, but would make physical sense (matching dimensions, etc.), consider adding it to an appropriate partial class for the involved unit type. If that partial class file does not exist yet, create it where similar files are located. Typed arithmetic helps preserve type safety and clarity in calculations.

`Disparity` is a property and should be placed in the `Properties` region of the class. Because `Disparity` and `PartialDerivative` are closely related, place `Disparity` at the bottom of the `Properties` region and `PartialDerivative` at the top of the `Methods` region, so they stay close to each other.

## Partial Derivatives
The `PartialDerivative` method should use a switch expression (C# 14 is used). Call the base class `PartialDerivative` in the default case; it will throw the expected exception if the equation class does not override all necessary cases. The case conditions and case bodies should be vertically aligned in two columns.

Every component of `RelatedEquations` should have a case in the switch.

If the equation class overrides any one of `RelatedEquations`, `Disparity`, or `PartialDerivative`, it should override all of them.

For an explicit equation, the PD value wrt self should return dimensionless minus one (usually) or dimensionless plus one, depending on the equation expression in LaTeX. Use the `Dimensionless.MinusOne` or `Dimensionless.One` static properties.

All PD switch cases should return analytical derivative expressions.

Use typed arithmetic as much as possible, as described in the `Disparity` section. If an overloaded operator is missing, but would make physical sense (matching dimensions, etc.), consider adding it to an appropriate partial class for the involved unit type. If that partial class file does not exist yet, create it where similar files are located. Typed arithmetic helps preserve type safety and clarity in calculations.

If typed arithmetic is not possible with existing or otherwise sensible overloaded operators, use untyped accessors such as `.Value` and return `Dimensionless`. Returning a typed value in PD helps diagnostics.
