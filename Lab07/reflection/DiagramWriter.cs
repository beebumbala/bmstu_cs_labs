using System.Reflection;
using System.Xml.Linq;
using Animals.attributes;

namespace Lab07.reflection;

public class DiagramWriter
{
    private BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public void Save(Assembly assembly, string path)
    {
        XElement root = new XElement("Assembly", new XAttribute("Name", assembly.GetName().Name!));

        foreach (Type type in assembly.GetTypes().Where(type => type.IsPublic).OrderBy(type => type.FullName))
        {
            XElement element = new XElement(type.IsEnum ? "Enum" : "Class",
                new XAttribute("Name", type.FullName!),
                new XAttribute("Abstract", type.IsAbstract));
            if (type.BaseType != null)
                element.Add(new XAttribute("BaseType", type.BaseType.FullName!));

            foreach (CommentAttribute attribute in type.GetCustomAttributes<CommentAttribute>(false))
                element.Add(new XElement("Attribute",
                    new XAttribute("Type", typeof(CommentAttribute).FullName!),
                    new XAttribute("Comment", attribute.Comment)));

            if (type.IsEnum)
            {
                foreach (string name in Enum.GetNames(type))
                    element.Add(new XElement("Value", new XAttribute("Name", name),
                        new XAttribute("Number", Convert.ToInt64(Enum.Parse(type, name)))));
            }
            else
            {
                foreach (ConstructorInfo constructor in type.GetConstructors(flags))
                    element.Add(new XElement("Constructor",
                        new XAttribute("Access", GetAccess(constructor)),
                        GetParameters(constructor)));

                foreach (PropertyInfo property in type.GetProperties(flags))
                    element.Add(new XElement("Property",
                        new XAttribute("Name", property.Name),
                        new XAttribute("Type", property.PropertyType.FullName!),
                        new XAttribute("Get", property.GetMethod == null ? "none" : GetAccess(property.GetMethod)),
                        new XAttribute("Set", property.SetMethod == null ? "none" : GetAccess(property.SetMethod))));

                foreach (FieldInfo field in type.GetFields(flags).Where(field => !field.Name.Contains('<')))
                    element.Add(new XElement("Field",
                        new XAttribute("Name", field.Name),
                        new XAttribute("Type", field.FieldType.FullName!),
                        new XAttribute("Access", field.IsPublic ? "public" : field.IsFamily ? "protected" : "private"),
                        new XAttribute("Static", field.IsStatic)));

                foreach (MethodInfo method in type.GetMethods(flags).Where(method => !method.IsSpecialName))
                    element.Add(new XElement("Method",
                        new XAttribute("Name", method.Name),
                        new XAttribute("ReturnType", method.ReturnType.FullName!),
                        new XAttribute("Access", GetAccess(method)),
                        new XAttribute("Abstract", method.IsAbstract),
                        new XAttribute("Virtual", method.IsVirtual),
                        new XAttribute("Static", method.IsStatic),
                        GetParameters(method)));
            }

            root.Add(element);
        }

        XDocument document = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        document.Save(path);
    }

    private IEnumerable<XElement> GetParameters(MethodBase method)
    {
        foreach (ParameterInfo parameter in method.GetParameters())
        {
            XElement element = new XElement("Parameter",
                new XAttribute("Name", parameter.Name!),
                new XAttribute("Type", parameter.ParameterType.FullName!),
                new XAttribute("Out", parameter.IsOut));
            if (parameter.HasDefaultValue)
                element.Add(new XAttribute("Default", parameter.DefaultValue!));
            yield return element;
        }
    }

    private string GetAccess(MethodBase method) =>
        method.IsPublic ? "public" : method.IsFamily ? "protected" :
        method.IsAssembly ? "internal" : "private";
}
