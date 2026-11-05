using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using F1Gest.Entities;

namespace F1GestObjectDesignTest
{
    // Comprueba que las propiedades de navegación (referencias a otras entidades del modelo)
    // se declaren como virtual para permitir el soporte de proxies de EF y mockeo.
    public class NavigationPropertiesAreVirtualTests
    {
        private const string ModelNamespace = "F1Gest.Entities";

        [Test]
        public void NavigationProperties_ShouldBeVirtual()
        {
            Assembly asm = typeof(Driver).Assembly; // any type from the model to locate the assembly

            var modelTypes = asm.GetTypes()
                .Where(t => t.IsClass && t.Namespace == ModelNamespace)
                .ToList();

            foreach (var type in modelTypes)
            {
                var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var prop in props)
                {
                    bool isNavigation = false;

                    // Case 1: property type is another model class
                    var propType = prop.PropertyType;
                    if (propType.IsClass && propType.Namespace == ModelNamespace)
                        isNavigation = true;

                    // Case 2: generic collection referencing a model type, e.g., ICollection<T>
                    if (!isNavigation && propType.IsGenericType)
                    {
                        var args = propType.GetGenericArguments();
                        if (args.Any(a => a.IsClass && a.Namespace == ModelNamespace))
                            isNavigation = true;
                    }

                    if (isNavigation)
                    {
                        var getter = prop.GetGetMethod();
                        var setter = prop.GetSetMethod();

                        bool isVirtual = (getter != null && getter.IsVirtual && !getter.IsFinal)
                                         || (setter != null && setter.IsVirtual && !setter.IsFinal);

                        Assert.That(isVirtual, Is.True,
                            $"Property '{type.FullName}.{prop.Name}' debe ser virtual porque referencia al modelo ({prop.PropertyType.Name}).");
                    }
                }
            }
        }
    }
}
