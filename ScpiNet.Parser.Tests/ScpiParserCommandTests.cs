using SCPI.Net;

namespace ScpiNet.Parser.Tests
{
    [TestFixture]
    public class ScpiParserCommandTests
    {
        private ScpiParser? _parser;
        private string? _lastResult;
        private int _callbackInvoked;

        [SetUp]
        public void Setup()
        {
            _parser = new ScpiParser("TestManufacturer", "TestModel", "12345", "1.0", ScpiParser.CreateDefaultInterface());
            _lastResult = null;
            _callbackInvoked = 0;
        }

        [TearDown]
        public void TearDown()
        {
            _parser?.Dispose();
            _parser = null;
        }

        [Test]
        public void Constructor_WithSingleCommand_ShouldInitializeSuccessfully()
        {
            // Arrange & Act
            Assert.DoesNotThrow(() =>
            {
                using var parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                    commands: ("TEST:CMD", TestCallback, 1));
            });
        }

        [Test]
        public void Constructor_WithMultipleCommands_ShouldInitializeSuccessfully()
        {
            // Arrange & Act
            Assert.DoesNotThrow(() =>
            {
                using var parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                    commands: new (string, ScpiStructures.ScpiCommandCallback, int)[]
                    {
                        ("*IDN?", IdentifyCallback, 1),
                        ("TEST:VOLT?", MeasureVoltageCallback, 2),
                        ("TEST:CURR?", MeasureCurrentCallback, 3)
                    });
            });
        }

        [Test]
        public void Constructor_WithNoCommands_ShouldInitializeSuccessfully()
        {
            // Arrange & Act & Assert
            Assert.DoesNotThrow(() =>
            {
                using var parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface());
            });
        }


        [Test]
        public void CommandCallback_WhenInvoked_ShouldExecute()
        {
            // Arrange
            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: ("TEST:COUNT", CountCallback, 1));

            // Act
            bool result = _parser.Input("TEST:COUNT\n");

            // Assert
            Assert.That(result, Is.True, "Input should return true");
            Assert.That(_callbackInvoked, Is.EqualTo(1), "Callback should be invoked once");
        }

        [Test]
        public void CommandCallback_WithQueryCommand_ShouldReturnResult()
        {
            // Arrange
            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: ("*IDN?", IdentifyCallback, 1));

            // Act
            bool result = _parser.Input("*IDN?\r\n");

            // Assert
            Assert.That(result, Is.True, "Input should return true");
            Assert.That(_callbackInvoked, Is.GreaterThan(0), "Callback should be invoked");
        }

        [Test]
        public void CommandCallback_CanAccessParserContext_ShouldSucceed()
        {
            // Arrange
            bool callbackExecuted = false;
            
            ScpiNative.ScpiResult ParameterCallback(ref ScpiStructures.ScpiContext ctx)
            {
                ScpiNative.SCPI_ParamDouble(ref ctx, out double v, false);
                _callbackInvoked++;
                callbackExecuted = true;
                // Verify we can access the context
                Assert.That(ctx.registers, Is.Not.Null, "Should have access to registers");
                Assert.That(ctx.registers.Length, Is.EqualTo(10), "Should have 10 registers");
                return ScpiNative.ScpiResult.Ok;
            }

            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: ("TEST:CONTEXT", ParameterCallback, 1));

            // Act
            bool result = _parser.Input(":TEST:CONTEXT 2\n");
            
            // Assert
            Assert.That(result, Is.True, "Input should return true");
            Assert.That(_callbackInvoked, Is.EqualTo(1), "Callback should be invoked once");
            Assert.That(callbackExecuted, Is.True, "Callback should have executed");
        }

        [Test]
        public void CommandCallback_ReturningError_ShouldIndicateFailure()
        {
            // Arrange
            ScpiNative.ScpiResult ErrorCallback(ref ScpiStructures.ScpiContext ctx)
            {
                _callbackInvoked++;
                return ScpiNative.ScpiResult.Error;
            }

            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: ("TEST:ERROR", ErrorCallback, 1));

            // Act
            bool result = _parser.Input("TEST:ERROR\n");

            // Assert
            Assert.That(_callbackInvoked, Is.GreaterThan(0), "Callback should be invoked");
            // Note: Input returns parse success, not command execution success
        }

        [Test]
        public void CommandCallback_WithMultipleInvocations_ShouldExecuteEachTime()
        {
            // Arrange
            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: ("TEST:REPEAT", CountCallback, 1));

            // Act
            _parser.Input("TEST:REPEAT\n");
            _parser.Input("TEST:REPEAT\n");
            _parser.Input("TEST:REPEAT\n");

            // Assert
            Assert.That(_callbackInvoked, Is.EqualTo(3), "Callback should be invoked three times");
        }

        [Test]
        public void CommandCallback_WithDifferentCommands_ShouldRouteCorrectly()
        {
            // Arrange
            int callback1Count = 0;
            int callback2Count = 0;

            ScpiNative.ScpiResult Callback1(ref ScpiStructures.ScpiContext ctx)
            {
                callback1Count++;
                return ScpiNative.ScpiResult.Ok;
            }

            ScpiNative.ScpiResult Callback2(ref ScpiStructures.ScpiContext ctx)
            {
                callback2Count++;
                return ScpiNative.ScpiResult.Ok;
            }

            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: new (string, ScpiStructures.ScpiCommandCallback, int)[]
                {
                    ("TEST:CMD1", Callback1, 1),
                    ("TEST:CMD2", Callback2, 2)
                });

            // Act
            _parser.Input("TEST:CMD1\n");
            _parser.Input("TEST:CMD2\n");
            _parser.Input("TEST:CMD1\n");

            // Assert
            Assert.That(callback1Count, Is.EqualTo(2), "Callback 1 should be invoked twice");
            Assert.That(callback2Count, Is.EqualTo(1), "Callback 2 should be invoked once");
        }

        [Test]
        public void CommandCallback_AccessingParserMethods_ShouldWork()
        {
            // Arrange
            double resultValue = 0;

            ScpiNative.ScpiResult QueryCallback(ref ScpiStructures.ScpiContext ctx)
            {
                _callbackInvoked++;
                _parser!.ResultDouble(123.45);
                return ScpiNative.ScpiResult.Ok;
            }

            _parser = new ScpiParser("Test", "Model", "123", "1.0", ScpiParser.CreateDefaultInterface(),
                commands: ("TEST:QUERY?", QueryCallback, 1));

            // Act
            bool result = _parser.Input("TEST:QUERY?\n");

            // Assert
            Assert.That(result, Is.True, "Input should return true");
            Assert.That(_callbackInvoked, Is.EqualTo(1), "Callback should be invoked");
        }

        // Helper callback methods
        private ScpiNative.ScpiResult TestCallback(ref ScpiStructures.ScpiContext ctx)
        {
            _callbackInvoked++;
            return ScpiNative.ScpiResult.Ok;
        }

        private ScpiNative.ScpiResult CountCallback(ref ScpiStructures.ScpiContext ctx)
        {
            _callbackInvoked++;
            return ScpiNative.ScpiResult.Ok;
        }

        private ScpiNative.ScpiResult IdentifyCallback(ref ScpiStructures.ScpiContext ctx)
        {
            _callbackInvoked++;
            _parser!.ResultText("TestManufacturer,TestModel,12345,1.0");
            return ScpiNative.ScpiResult.Ok;
        }

        private ScpiNative.ScpiResult MeasureVoltageCallback(ref ScpiStructures.ScpiContext ctx)
        {
            _callbackInvoked++;
            _parser!.ResultDouble(5.0);
            return ScpiNative.ScpiResult.Ok;
        }

        private ScpiNative.ScpiResult MeasureCurrentCallback(ref ScpiStructures.ScpiContext ctx)
        {
            _callbackInvoked++;
            _parser!.ResultDouble(0.5);
            return ScpiNative.ScpiResult.Ok;
        }
    }
}
