using SCPI.Net;

namespace ScpiNet.Parser.Tests
{
    [TestFixture]
    public class ScpiParserTests
    {
        private ScpiParser? _parser;

        [SetUp]
        public void Setup()
        {
            _parser = new ScpiParser("TestManufacturer", "TestModel", "12345", "1.0.0", ScpiParser.CreateDefaultInterface());
        }

        [TearDown]
        public void TearDown()
        {
            _parser?.Dispose();
            _parser = null;
        }

        [Test]
        public void Constructor_InitializesParser()
        {
            // Assert
            Assert.That(_parser, Is.Not.Null);
            Assert.That(_parser!.IsInitialized, Is.True);
        }

        [Test]
        public void Constructor_WithCustomParameters_CreatesParser()
        {
            // Arrange & Act
            using var parser = new ScpiParser("Acme", "Model X", "SN001", "2.0", ScpiParser.CreateDefaultInterface(), 2048, 20);

            // Assert
            Assert.That(parser.IsInitialized, Is.True);
        }

        [Test]
        public void Input_WithNullCommand_ReturnsFalse()
        {
            // Act
            var result = _parser!.Input(null!);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Input_WithEmptyCommand_ReturnsFalse()
        {
            // Act
            var result = _parser!.Input(string.Empty);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Input_WithValidCommand_ReturnsTrue()
        {
            // Act
            var result = _parser!.Input("*IDN?");

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void ErrorCount_InitiallyZero()
        {
            // Act
            var count = _parser!.ErrorCount;

            // Assert
            Assert.That(count, Is.EqualTo(0));
        }

        [Test]
        public void ErrorPush_IncreasesErrorCount()
        {
            // Arrange
            var initialCount = _parser!.ErrorCount;

            // Act
            _parser.ErrorPush(-100); // Command error

            // Assert
            Assert.That(_parser.ErrorCount, Is.GreaterThan(initialCount));
        }

        [Test]
        public void ErrorTranslate_WithValidErrorCode_ReturnsMessage()
        {
            // Act
            var message = ScpiParser.ErrorTranslate(0);

            // Assert
            Assert.That(message, Is.Not.Null);
            Assert.That(message, Is.Not.Empty);
        }

        [Test]
        public void ErrorTranslate_WithCommandError_ReturnsCommandErrorMessage()
        {
            // Act
            var message = ScpiParser.ErrorTranslate(-100);

            // Assert
            Assert.That(message, Is.Not.Null);
            Assert.That(message.ToLower(), Does.Contain("command").Or.Contain("error"));
        }

        [Test]
        public void Match_WithMatchingPattern_ReturnsTrue()
        {
            // Act
            var result = ScpiParser.Match("MEAS:VOLT?", "MEAS:VOLT?");

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Match_WithNonMatchingPattern_ReturnsFalse()
        {
            // Act
            var result = ScpiParser.Match("MEAS:VOLT?", "MEAS:CURR?");

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Match_WithNullPattern_ReturnsFalse()
        {
            // Act
            var result = ScpiParser.Match(null!, "MEAS:VOLT?");

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void Match_WithNullValue_ReturnsFalse()
        {
            // Act
            var result = ScpiParser.Match("MEAS:VOLT?", null!);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public void ResultText_WithValidText_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultText("Test Result"));
        }

        [Test]
        public void ResultText_WithNull_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultText(null!));
        }

        [Test]
        public void ResultInt32_WithValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultInt32(42));
        }

        [Test]
        public void ResultDouble_WithValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultDouble(3.14159));
        }

        [Test]
        public void ResultBool_WithTrue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultBool(true));
        }

        [Test]
        public void ResultBool_WithFalse_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultBool(false));
        }

        [Test]
        public void Dispose_CanBeCalledMultipleTimes()
        {
            // Arrange
            var parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface());

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                parser.Dispose();
                parser.Dispose();
            });
        }

        [Test]
        public void AfterDispose_MethodsThrowObjectDisposedException()
        {
            // Arrange
            var parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface());
            parser.Dispose();

            // Act & Assert
            Assert.Throws<ObjectDisposedException>(() => parser.Input("*IDN?"));
        }

        [Test]
        public void CoreCls_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.CoreCls());
        }

        [Test]
        public void CoreRst_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.CoreRst());
        }

        [Test]
        public void CoreIdnQ_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.CoreIdnQ());
        }
    }
}
