using Moq;
using NUnit.Framework;
using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Core.Automation;

namespace UiAutomation.Framework.Tests
{
    [TestFixture]
    public class TypedElementAccessorTests
    {
        [Test]
        public void Get_Should_Resolve_And_Adapt_Element()
        {
            var rawElement = new object();
            var uiAdapter = new Mock<IUiElementAdapter>(MockBehavior.Strict);

            var resolver = new Mock<IElementResolver>(MockBehavior.Strict);
            resolver.Setup(x => x.Resolve(It.IsAny<object>(), "CustomerMaintenance.CustomerCode"))
                .Returns(rawElement);

            var adapterFactory = new Mock<IUiElementAdapterFactory>(MockBehavior.Strict);
            adapterFactory.Setup(x => x.Create(rawElement))
                .Returns(uiAdapter.Object);

            var accessor = new TypedElementAccessor(resolver.Object, adapterFactory.Object, new object());

            var result = accessor.Get("CustomerMaintenance.CustomerCode");

            Assert.That(result, Is.SameAs(uiAdapter.Object));
            resolver.VerifyAll();
            adapterFactory.VerifyAll();
        }
    }
}
