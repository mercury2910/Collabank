using Abp.Dependency;
using GraphQL;
using GraphQL.Types;
using GSOFTcore.gAMSPro.Queries.Container;

namespace GSOFTcore.gAMSPro.Schemas
{
    public class MainSchema : Schema, ITransientDependency
    {
        public MainSchema(IDependencyResolver resolver) :
            base(resolver)
        {
            Query = resolver.Resolve<QueryContainer>();
        }
    }
}