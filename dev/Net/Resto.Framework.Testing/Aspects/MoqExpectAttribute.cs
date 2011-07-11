using System;
using System.Linq.Expressions;
using Moq;
using Moq.Language.Flow;

namespace Resto.Framework.Testing.Aspects
{
    public abstract class MoqExpectAttribute : CustomActionsMockAttribute
    {
        private readonly ExpectContext context;
        private readonly bool verifiable;

        protected MoqExpectAttribute(ExpectContext context, bool verifiable)
        {
            this.context = context;
            this.verifiable = verifiable;
        }

        protected internal override void BeforeSetup(MockFactory mockery)
        {
            var r = context.MoqExpect(mockery);
            if (verifiable)
                r.Verifiable();
        }

        protected internal override void AfterTeardown(MockFactory mockery)
        {
        }

        public abstract class ExpectContext
        {
            public abstract IReturnsResult MoqExpect(MockFactory mockery);
        }

        protected sealed class ExpectGetContext<TObject, TProperty> : ExpectContext where TObject : class
        {
            private readonly Func<TObject> obj;
            private readonly Expression<Func<TObject, TProperty>> func;
            private readonly Func<MockFactory, TProperty> result;

            public ExpectGetContext(Func<TObject> obj, Expression<Func<TObject, TProperty>> func, Func<MockFactory, TProperty> result)
            {
                this.obj = obj;
                this.func = func;
                this.result = result;
            }

            public override IReturnsResult MoqExpect(MockFactory mockery)
            {
                return obj().MoqExpectGet(func).Returns(result(mockery));
            }
        }
    }
}
