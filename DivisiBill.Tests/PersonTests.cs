using DivisiBill.Models;
using System.Runtime.Serialization;
using System.Xml;

namespace DivisiBill.Tests;

[TestClass]
public class PersonTests
{
    [TestMethod]
    public void NicknameSetterAcceptsNewValueWhenOldNicknameIsNull()
    {
        Person person = new()
        {
            FirstName = "Alice",
            LastName = "Smith"
        };

        person.Nickname = "Al";

        Assert.AreEqual("Al", person.Nickname);
        Assert.AreEqual("Al (Alice Smith)", person.DisplayName);
    }

    [TestMethod]
    public void NicknameSetterAllowsBlankNicknameToBeCleared()
    {
        Person person = new()
        {
            FirstName = "Alice",
            LastName = "Smith",
            Nickname = "Al" // used to set nickname field
        };

        person.Nickname = null;

        Assert.AreEqual("Alice", person.Nickname);
    }

    [TestMethod]
    public void PersonListCanBeSerializedWithDataContractSerializer()
    {
        DataContractSerializer serializer = new(typeof(List<Person>));
        using MemoryStream stream = new();
        List<Person> people =
        [
            new(Guid.Parse("8C720F0B-7062-4482-B55E-E7E19DCF3791"))
            {
                FirstName = "Alice",
                LastName = "Smith"
            }
        ];

        using (XmlWriter writer = XmlWriter.Create(stream))
            serializer.WriteObject(writer, people);

        stream.Position = 0;
        using XmlReader reader = XmlReader.Create(stream);
        List<Person> deserialized = (List<Person>)serializer.ReadObject(reader);

        Assert.IsNotNull(deserialized);
        Assert.AreEqual(1, deserialized.Count);
        Assert.AreEqual("Alice", deserialized[0].FirstName);
        Assert.AreEqual("Smith", deserialized[0].LastName);
    }
}
