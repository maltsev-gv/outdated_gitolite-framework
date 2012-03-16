using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class CommandLineParametersTest : TestBase
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CommandLineParameters_Constructor_ArgsIsNull()
        {
            // ReSharper disable AssignNullToNotNullAttribute
            new CommandLineParameters((string[])null);
            // ReSharper restore AssignNullToNotNullAttribute
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void CommandLineParameters_Constructor_ArgsContainsNullOrEmpty([Values(null, "")] string value)
        {
            new CommandLineParameters(value);
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void CommandLineParameters_Constructor_InvalidArgument([ValueSource("InvalidArguments")] string value)
        {
            new CommandLineParameters(value);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CommandLineParameters_Constructor_DictionaryIsNull()
        {
            // ReSharper disable AssignNullToNotNullAttribute
            new CommandLineParameters((IDictionary<string, string>)null);
            // ReSharper restore AssignNullToNotNullAttribute
        }

        [TestCase("/key=value", "key", "value")]
        [TestCase("/key=\"value with spaces\"", "key", "value with spaces")]
        [TestCase("/key42=value/with/slashes\\and\\backslashes", "key42", "value/with/slashes\\and\\backslashes")]
        [Test]
        public void CommandLineParameters_ParseAndSerialize(string argument, string key, string value)
        {
            var parameters = new CommandLineParameters(argument);
            Assert.AreEqual(value, parameters[key]);

            parameters = new CommandLineParameters(new Dictionary<string, string> { { key, value } });
            Assert.AreEqual(argument, parameters.ToString());
        }

        [TestCase("key", "value", "anotherkey", "anothervalue", "/key=value /anotherkey=anothervalue")]
        [TestCase("key", "value with spaces", "anotherkey", "anothervalue", "/key=\"value with spaces\" /anotherkey=anothervalue")]
        // вариант, когда передаваемое значение заключено в кавычки, не поддерживается
        //[TestCase("key", "\"value with spaces and quotes\"", "anotherkey", "anothervalue", "/key=\"\"\"\"value with spaces and quotes\"\" /anotherkey=anothervalue")]
        [Test]
        public void CommandLineParameters_Serialize(string key1, string value1, string key2, string value2, string serialized)
        {
            var parameters = new CommandLineParameters(new Dictionary<string, string> { { key1, value1 }, { key2, value2 } });
            Assert.AreEqual(serialized, parameters.ToString());
        }

        [NotNull]
        [UsedImplicitly] // используется через ValueSource
        private IEnumerable<string> InvalidArguments
        {
            get
            {
                yield return "string";
                yield return "/";
                yield return "/key";
                yield return "/key=";
                yield return "key=value";
                yield return "key value";
            }
        }
    }
}
