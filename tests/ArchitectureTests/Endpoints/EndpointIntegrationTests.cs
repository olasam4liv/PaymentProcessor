using System.Reflection;
using Shouldly;
using Web.Api.Endpoints;

namespace ArchitectureTests.Endpoints;

/// <summary>
/// General integration tests for all endpoint implementations.
/// Tests overall endpoint counts, organization, and architecture.
/// Specific endpoint tests are in TodosEndpointTests.cs and UsersEndpointTests.cs
/// </summary>
public class EndpointIntegrationTests : BaseTest
{
    /// <summary>
    /// Gets all endpoint types from the presentation assembly.
    /// </summary>
    private List<Type> GetAllEndpointTypes()
    {
        return PresentationAssembly
            .GetTypes()
            .Where(t => t.Namespace?.StartsWith("Web.Api.Endpoints", StringComparison.Ordinal) == true &&
                        t is { IsInterface: false, IsAbstract: false } &&
                        typeof(IEndpoint).IsAssignableFrom(t))
            .ToList();
    }

    #region Overall Endpoint Count Tests

    [Fact]
    public void TotalEndpointCount_ShouldBeCorrect()
    {
        // Arrange
        const int expectedTotalEndpoints = 18;

        // Act
        List<Type> allEndpoints = GetAllEndpointTypes();

        // Assert
        allEndpoints.Count.ShouldBe(expectedTotalEndpoints,
            $"Expected {expectedTotalEndpoints} total endpoints, found {allEndpoints.Count}");
    }

    #endregion

    #region Endpoint Organization Tests

    [Fact]
    public void AllEndpoints_ShouldBeInCorrectNamespaces()
    {
        // Arrange
        List<Type> endpointTypes = GetAllEndpointTypes();
        string[] validNamespacePrefixes = new[] 
        { 
            "Web.Api.Endpoints.Todos", 
            "Web.Api.Endpoints.Users",
            "Web.Api.Endpoints.Encryption",
            "Web.Api.Endpoints.ApiClients",
            "Web.Api.Endpoints.Documentation"
        };

        // Act & Assert
        List<string> invalidNamespaces = new();

        foreach (Type endpointType in endpointTypes)
        {
            if (endpointType.Namespace == null || 
                !validNamespacePrefixes.Any(prefix => endpointType.Namespace.StartsWith(prefix, StringComparison.Ordinal)))
            {
                invalidNamespaces.Add($"{endpointType.Name} in {endpointType.Namespace}");
            }
        }

        invalidNamespaces.ShouldBeEmpty(
            $"All endpoints should be in allowed namespaces (Todos, Users, Encryption, ApiClients):\n{string.Join("\n", invalidNamespaces)}");
    }

    [Fact]
    public void AllEndpoints_ShouldImplementIEndpoint()
    {
        // Arrange
        List<Type> endpointTypes = GetAllEndpointTypes();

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
            $"The following types don't implement IEndpoint:\n{string.Join("\n", nonEndpointTypes)}");
    }

    #endregion
}
