using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using BLToolkit.Reflection.Emit;
using JetBrains.Annotations;
using Moq;
using Resto.Framework.Common;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class MockFieldAspect : ITestDecoratorAspect
    {
        private readonly Dictionary<Type, Context> contexts = new Dictionary<Type, Context>();
        private static readonly Context NullContext = new Context();
        private static readonly Context InvalidFixtureTypeExceptionContext = new Context(GetInvalidFixtureTypeException, _ => {});
        private static readonly MethodInfo GetFixtureMethodInfo;
        private static readonly FieldInfo MockeryFieldInfo;
        private static readonly MethodInfo MockeryCreateMethodInfo;

        static MockFieldAspect()
        {
            GetFixtureMethodInfo = ((PropertyInfo)ExpressionHelper.GetMemberInfo((NUnitTestDecorator t) => t.Fixture)).GetGetMethod();
            MockeryFieldInfo = ((FieldInfo)ExpressionHelper.GetMemberInfo((TestFixtureBase t) => t.Mockery));
            MockeryCreateMethodInfo = typeof (MockFactory).GetMethods().Single(m => m.Name == "Create" && !m.GetParameters().Any());
        }

        public void Decorate(NUnitTestDecorator test)
        {
            var ctx = GetOrCreateContext(test.FixtureType);
            if (ctx == NullContext)
                return;
            test.AddBeforeSetUpAfterTearDown(() => ctx.SetUp(test), () => ctx.TearDown(test));
        }

        private Context GetOrCreateContext(Type fixtureType)
        {
            if (!contexts.ContainsKey(fixtureType))
            {
                var fields = fixtureType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .Where(fi => fi.GetCustomAttributes(typeof (MockFieldAttribute), true).Any()).ToArray();
                contexts[fixtureType] = fields.Length > 0
                    ? typeof(TestFixtureBase).IsAssignableFrom(fixtureType) 
                        ? new Context(EmitSetUp(fields, fixtureType), EmitTearDown(fields, fixtureType))
                        : InvalidFixtureTypeExceptionContext
                    : NullContext;
            }
            return contexts[fixtureType];
        }

        private static void GetInvalidFixtureTypeException(NUnitTestDecorator obj)
        {
            throw new InvalidOperationException("MockFieldAttribute can be used only with tests which TestFixture is inherited from TestFixtureBase");
        }

        private static Action<NUnitTestDecorator> EmitSetUp(IEnumerable<FieldInfo> fields, Type fixtureType)
        {
            var m = new DynamicMethod("SetMockFields", typeof(void), new[] { typeof(NUnitTestDecorator) }, fixtureType);
            var emit = new EmitHelper(m.GetILGenerator());

            emit.DeclareLocal(fixtureType);
            emit = emit
                .nop
                .ldarg_0
                .callvirt(GetFixtureMethodInfo)
                .castclass(fixtureType)
                .stloc_0;
            foreach (var fieldInfo in fields)
            {
                var fieldType = fieldInfo.FieldType;
                var genericCreate = MockeryCreateMethodInfo.MakeGenericMethod(fieldType);
                var mockObject = typeof(Mock<>).MakeGenericType(fieldType).GetProperties()
                    .Single(p => p.PropertyType == fieldType).GetGetMethod();
                emit
                    .ldloc_0
                    .ldloc_0
                    .ldfld(MockeryFieldInfo)
                    .callvirt(genericCreate)
                    .callvirt(mockObject)
                    .stfld(fieldInfo);
            }
            emit.ret();
            return (Action<NUnitTestDecorator>)m.CreateDelegate(typeof(Action<NUnitTestDecorator>));
        }

        private static Action<NUnitTestDecorator> EmitTearDown(IEnumerable<FieldInfo> fields, Type fixtureType)
        {
            var m = new DynamicMethod("ClearMockFields", typeof(void), new[] { typeof(NUnitTestDecorator) }, fixtureType);
            var emit = new EmitHelper(m.GetILGenerator());

            emit.DeclareLocal(fixtureType);
            emit = emit
                .nop
                .ldarg_0
                .callvirt(GetFixtureMethodInfo)
                .castclass(fixtureType)
                .stloc_0;
            foreach (var fieldInfo in fields)
            {
                emit
                    .ldloc_0
                    .ldnull
                    .stfld(fieldInfo);
            }
            emit.ret();
            return (Action<NUnitTestDecorator>)m.CreateDelegate(typeof(Action<NUnitTestDecorator>));
        }


        public static TField GetMock<TFixture, TField>(TFixture fixture)
            where TFixture : TestFixtureBase
            where TField : class
        {
            return fixture.Mockery.Create<TField>().Object;
        }

        private sealed class Context
        {
            public readonly Action<NUnitTestDecorator> SetUp;
            public readonly Action<NUnitTestDecorator> TearDown;

            public Context()
            {
                
            }

            public Context(Action<NUnitTestDecorator> setUp, Action<NUnitTestDecorator> tearDown)
            {
                SetUp = setUp;
                TearDown = tearDown;
            }
        }
    }

    class Samp : TestFixtureBase
    {
        private IDisposable d1;
        private IConvertible d2;

        public static void SetUp(NUnitTestDecorator decorator)
        {
            var fixture = (Samp) decorator.Fixture;
            fixture.d1 = fixture.Mockery.Create<IDisposable>().Object;
            fixture.d2 = fixture.Mockery.Create<IConvertible>().Object;
        }
    }
}
