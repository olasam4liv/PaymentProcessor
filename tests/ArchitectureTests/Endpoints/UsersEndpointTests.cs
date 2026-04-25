using System.Reflection;
using Shouldly;
using Web.Api.Endpoints;

namespace ArchitectureTests.Endpoints;

/// <summary>
/// Unit tests for Users endpoints.
/// Tests endpoint structure, configuration, and instantiation.
/// </summary>
public class UsersEndpointTests : BaseTest
{
    /// <summary>
    /// Gets all Users endpoint types from the presentation assembly.
    /// </summary>
    private List<Type> GetUsersEndpointTypes()
    {
        return PresentationAssembly
            .GetTypes()
            .Where(t => t.Namespace == "Web.Api.Endpoints.Users" &&
                        t is { IsInterface: false, IsAbstract: false } &&
                        typeof(IEndpoint).IsAssignableFrom(t))
            .ToList();
    }

    #region Instantiation Tests

    [Fact]
    public void AllUsersEndpoints_ShouldBeInstantiable()
    {
        // Arrange
        List<Type> endpointTypes = GetUsersEndpointTypes();

        // Act & Assert
        List<string> failedInstantiations = new();

        foreach (Type endpointType in endpointTypes)
        {
            try
            {
                object? instance = Activator.CreateInstance(endpointType);
                instance.ShouldNotBeNull($"Failed to instantiate {endpointType.Name}");
            }
            catch (Exception ex)
            {
                failedInstantiations.Add($"{endpointType.Name}: {ex.Message}");
            }
        }

        failedInstantiations.ShouldBeEmpty(
            $"The following Users endpoints could not be instantiated:\n{string.Join("\n", failedInstantiations)}");
    }

    #endregion

    #region Method Tests

    [Fact]
    public void AllUsersEndpoints_ShouldHaveMapEndpointMethod()
    {
        // Arrange
        List<Type> endpointTypes = GetUsersEndpointTypes();

        // Act & Assert
        List<string> missingMethods = new();

        foreach (Type endpointType in endpointTypes)
        {
            MethodInfo? mapEndpointMethod = endpointType.GetMethod("MapEndpoint",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            if (mapEndpointMethod == null)
            {
                missingMethods.Add(endpointType.Name);
            }
            else
            {
                mapEndpointMethod.IsPublic.ShouldBeTrue(
                    $"{endpointType.Name}.MapEndpoint should be public");
            }
        }

        missingMethods.ShouldBeEmpty(
            $"The following Users endpoints are missing MapEndpoint method:\n{string.Join("\n", missingMethods)}");
    }

    #endregion

    #region Structure Tests

    [Fact]
    public void AllUsersEndpoints_ShouldNotHavePublicFields()
    {
        // Arrange
        List<Type> endpointTypes = GetUsersEndpointTypes();

        // Act & Assert
        List<string> endpointsWithPublicFields = new();

        foreach (Type endpointType in endpointTypes)
        {
            FieldInfo[] publicFields = endpointType.GetFields(
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.IgnoreCase);

            if (publicFields.Length > 0)
            {
                endpointsWithPublicFields.Add(
                    $"{endpointType.Name}: {string.Join(", ", publicFields.Select(f => f.Name))}");
            }
        }

        endpointsWithPublicFields.ShouldBeEmpty(
            $"Users endpoints should not have public fields:\n{string.Join("\n", endpointsWithPublicFields)}");
    }

    [Fact]
    public void AllUsersEndpoints_ShouldHaveValidConstructors()
    {
        // Arrange
        List<Type> endpointTypes = GetUsersEndpointTypes();

        // Act & Assert
        List<string> invalidConstructors = new();

        foreach (Type endpointType in endpointTypes)
        {
            ConstructorInfo[] constructors = endpointType.GetConstructors();

            // Endpoints should have at least one public constructor
            if (constructors.Length == 0)
            {
                invalidConstructors.Add($"{endpointType.Name}: No public constructors found");
                continue;
            }

            // Check that at least one constructor is parameterless
            ConstructorInfo? parameterless = constructors.FirstOrDefault(c => c.GetParameters().Length == 0);
            bool hasValidConstructor = parameterless != null;

            if (!hasValidConstructor)
            {
                invalidConstructors.Add($"{endpointType.Name}: No parameterless constructor found");
            }
        }

        invalidConstructors.ShouldBeEmpty(
            $"Users endpoints have invalid constructors:\n{string.Join("\n", invalidConstructors)}");
    }

    #endregion

    #region Count and Naming Tests

    [Fact]
    public void UsersEndpoints_CountShouldBeCorrect()
    {
        // Arrange
        const int expectedUserEndpoints = 5;

        // Act
        List<Type> userEndpoints = GetUsersEndpointTypes();

        // Assert
        userEndpoints.Count.ShouldBe(expectedUserEndpoints,
            $"Expected {expectedUserEndpoints} user endpoints, found {userEndpoints.Count}: {string.Join(", ", userEndpoints.Select(u => u.Name))}");
    }

    [Fact]
    public void AllUsersEndpoints_ShouldImplementIEndpoint()
    {
        // Arrange
        List<Type> endpointTypes = GetUsersEndpointTypes();

        // Act & Assert
        List<string> nonEndpointTypes = new();

        foreach (Type endpointType in endpointTypes)
        {
            if (!typeof(IEndpoint).IsAssignableFrom(endpointType))
            {
                nonEndpointTypes.Add(endpointType.Name);
            }
        }

        nonEndpointTypes.ShouldBeEmpty(
            $"The following Users endpoint types don't implement IEndpoint:\n{string.Join("\n", nonEndpointTypes)}");
    }

    [Fact]
    public void AllUsersEndpoints_ShouldFollowNamingConventions()
    {
        // Arrange
        List<Type> endpointTypes = GetUsersEndpointTypes();

        // Act & Assert
        List<string> namingViolations = new();

        foreach (Type endpointType in endpointTypes)
        {
            string name = endpointType.Name;

            // Check if name starts with lowercase (bad)
            if (char.IsLower(name[0]))
            {
                namingViolations.Add($"{name}: Should start with uppercase");
            }

            // Check if name contains underscores (bad)
            if (name.Contains('_'))
            {
                namingViolations.Add($"{name}: Should use PascalCase, not snake_case");
            }
        }

        namingViolations.ShouldBeEmpty(
            $"Users endpoints violate naming conventions:\n{string.Join("\n", namingViolations)}");
    }

    [Fact]
    public void UsersEndpoints_ShouldHaveExpectedNames()
    {
        // Arrange
        string[] expectedNames = { "ConfirmEmailEndpoint", "GetById", "Login", "Register", "RegisterV2" };
        List<Type> endpointTypes = GetUsersEndpointTypes();
        var actualNames = endpointTypes.Select(t => t.Name).ToHashSet();

        // Act & Assert
        var missingEndpoints = expectedNames.Where(name => !actualNames.Contains(name)).ToList();

        missingEndpoints.ShouldBeEmpty(
            $"The following expected Users endpoints are missing: {string.Join(", ", missingEndpoints)}");
    }

    #endregion
}
