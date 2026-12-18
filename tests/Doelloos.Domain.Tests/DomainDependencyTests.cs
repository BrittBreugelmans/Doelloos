using Xunit;

namespace Doelloos.Domain.Tests
{
    public class DomainDependencyTests
    {
        [Fact]
        public void DomainAssembly_ReferencesNoInfrastructureAssemblies()
        {
            //Arrange
            string[] forbidden = ["Microsoft.AspNetCore","Microsoft.EntityFrameworkCore", "Npgsql"];
            
            //Act
            var references = typeof(DomainAssembly).Assembly.GetReferencedAssemblies();
            
            //Assert
            Assert.DoesNotContain(references, reference => forbidden.Any(prefix => reference.Name!.StartsWith(prefix, StringComparison.Ordinal)));
        }
    }
        
}