using SCPI.Net;

namespace ScpiNet.Parser.Tests
{
    [TestFixture]
    public class ScpiParserParameterTests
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
        public void ParamInt32_WithMandatory_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamInt32(out int value, mandatory: true));
        }

        [Test]
        public void ParamInt32_WithOptional_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamInt32(out int value, mandatory: false));
        }

        [Test]
        public void ParamUInt32_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamUInt32(out uint value));
        }

        [Test]
        public void ParamInt64_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamInt64(out long value));
        }

        [Test]
        public void ParamUInt64_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamUInt64(out ulong value));
        }

        [Test]
        public void ParamFloat_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamFloat(out float value));
        }

        [Test]
        public void ParamDouble_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamDouble(out double value));
        }

        [Test]
        public void ParamBool_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ParamBool(out bool value));
        }

        [Test]
        public void ResultUInt32_WithValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultUInt32(42u));
        }

        [Test]
        public void ResultInt64_WithValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultInt64(1234567890L));
        }

        [Test]
        public void ResultUInt64_WithValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultUInt64(1234567890UL));
        }

        [Test]
        public void ResultFloat_WithValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultFloat(3.14f));
        }

        [Test]
        public void ResultFloat_WithNegativeValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultFloat(-3.14f));
        }

        [Test]
        public void ResultDouble_WithNegativeValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultDouble(-3.14159));
        }

        [Test]
        public void ResultInt32_WithNegativeValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultInt32(-42));
        }

        [Test]
        public void ResultInt64_WithNegativeValue_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _parser!.ResultInt64(-1234567890L));
        }
    }
}
