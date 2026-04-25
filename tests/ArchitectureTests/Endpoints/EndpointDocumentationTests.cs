using System.Reflection;
using System.Xml.Linq;
using Shouldly;
using Web.Api.Endpoints;

namespace ArchitectureTests.Endpoints;

/// <summary>
/// Tests to ensure all endpoints are properly documented with OpenAPI/Swagger metadata.
/// These tests use reflection to verify that endpoints have proper documentation configured.
/// This forces contributors to add documentation to the actual code, not just text in comments.
/// </summary>
public class EndpointDocumentationTests : BaseTest
{
    [Fact]
    public void AllEndpoints_ShouldImplementIEndpoint()
    {
        // Get all types in the Web.Api assembly that are endpoint classes
        List<Type> endpointTypes = GetAllEndpointTypes();

        endpointTypes.ShouldNotBeEmpty("No endpoints found in Web.Api.Endpoints namespace");
    }

    [Fact]
    public void AllEndpoints_ShouldHaveXmlDocumentation()
    {
        // Get the XML documentation file generated at build time
        string assemblyPath = PresentationAssembly.Location;
        string xmlPath = Path.ChangeExtension(assemblyPath, ".xml");

        File.Exists(xmlPath).ShouldBeTrue(
            $"XML documentation file not found at {xmlPath}. " +
            $"Ensure GenerateDocumentationFile is enabled in Web.Api.csproj");

        var xmlDoc = XDocument.Load(xmlPath);
        var documentedTypes = xmlDoc.Descendants("member")
            .Where(m => m.Attribute("name")?.Value.StartsWith("T:", StringComparison.Ordinal) == true)
            .Select(m => m.Attribute("name")!.Value.Substring(2))
            .ToHashSet();

        List<Type> endpointTypes = GetAllEndpointTypes();
        List<string> undocumentedTypes = new();

        foreach (Type endpointType in endpointTypes)
        {
            string fullName = endpointType.FullName ?? endpointType.Name;
            if (!documentedTypes.Contains(fullName))
            {
                undocumentedTypes.Add($"{endpointType.Name} (in {endpointType.Namespace})");
            }
        }

        undocumentedTypes.ShouldBeEmpty(
            $"All endpoint classes must have XML documentation (/// <summary>). " +
            $"Contributors must add /// <summary> comments above each endpoint class. " +
            $"Missing documentation for:\n{string.Join("\n", undocumentedTypes)}");
    }

    [Fact]
    public void AllEndpoints_MapEndpointMethod_ShouldCallRequiredExtensionMethods()
    {
        // This test verifies that the MapEndpoint method body calls the required OpenAPI extension methods
        // by examining the IL code of the method
        List<Type> endpointTypes = GetAllEndpointTypes();
        List<string> endpointsWithMissingCalls = new();

        foreach (Type endpointType in endpointTypes)
        {
            MethodInfo? mapEndpointMethod = endpointType.GetMethod("MapEndpoint");
            if (mapEndpointMethod == null)
            {
                endpointsWithMissingCalls.Add($"{endpointType.Name}: MapEndpoint method not found");
                continue;
            }

            // Get the IL code of the method
            System.Reflection.MethodBody? methodBody = mapEndpointMethod.GetMethodBody();
            if (methodBody == null)
            {
                endpointsWithMissingCalls.Add($"{endpointType.Name}: Cannot read MapEndpoint method body");
                continue;
            }

            byte[] il = methodBody.GetILAsByteArray() ?? Array.Empty<byte>();
            
            // Get all method calls in the IL
            Module module = endpointType.Module;
            List<string> calledMethods = new();

            for (int i = 0; i < il.Length; i++)
            {
                // Look for call/callvirt instructions (0x28 = call, 0x6F = callvirt)
                if ((il[i] == 0x28 || il[i] == 0x6F) && i + 4 < il.Length)
                {
                    // Read the metadata token (next 4 bytes, little-endian)
                    int token = BitConverter.ToInt32(il, i + 1);
                    try
                    {
                        MethodBase? calledMethod = module.ResolveMethod(token);
                        if (calledMethod != null)
                        {
                            calledMethods.Add(calledMethod.Name);
                        }
                    }
                    catch
                    {
                        // Ignore resolution failures
                    }
                }
            }

            // Check for required method calls
            List<string> missingCalls = new();

            if (!calledMethods.Contains("WithTags"))
            {
                missingCalls.Add(".WithTags()");
            }

            if (!calledMethods.Contains("Produces") && 
                !calledMethods.Any(m => m.StartsWith("Produces", StringComparison.Ordinal)))
            {
                missingCalls.Add(".Produces() or .Produces<T>()");
            }

            if (!calledMethods.Contains("WithOpenApi"))
            {
                missingCalls.Add(".WithOpenApi()");
            }

            if (missingCalls.Count > 0)
            {
                endpointsWithMissingCalls.Add(
                    $"{endpointType.Name}: MapEndpoint must call {string.Join(", ", missingCalls)}");
            }
        }

        endpointsWithMissingCalls.ShouldBeEmpty(
            $"All endpoint MapEndpoint methods must call required OpenAPI extension methods. " +
            $"Contributors must add .WithTags(), .Produces<T>(), and .WithOpenApi() to their endpoint mapping. " +
            $"Issues found:\n{string.Join("\n", endpointsWithMissingCalls)}");
    }

    private static List<Type> GetAllEndpointTypes()
    {
        return PresentationAssembly
            .GetTypes()
            .Where(t => t.Namespace?.StartsWith("Web.Api.Endpoints", StringComparison.Ordinal) == true &&
                        t is { IsInterface: false, IsAbstract: false } &&
                        typeof(IEndpoint).IsAssignableFrom(t))
            .ToList();
    }
}
